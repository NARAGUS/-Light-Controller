using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using System.Runtime.InteropServices;
using System.Diagnostics.Tracing;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using CEViS_FlexibleLightControl;


namespace Flexible_Light_Controller
{
    public partial class Form1 : Form
    {
        //private List<SettingsManager _manager = new SettingsManager();
        public List<ControllerSettings> _manager = new List<ControllerSettings>();
        private DimmerLight _mainLight;
        private int _currentController;
        int DutyCycle_Value;
        string serialDataSend;
        string serialDataReceive;
        bool PIC_Connected_Flag = false;
        bool Software_Connect_Flag = false;
        bool Save_Retrieve_Flag = false;
        int MaxLines = 100;
        int lastDutyCycleValue = -1;
        int _CurrentControl;
        private bool _isLoading;


        public Form1()
        {
            InitializeComponent();
            InitializeControllers();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSettings();
            FuncGetPortNames();
            serialPort1.Close(); 
            DutyCycle_Value = DutyCycle_Trackbar.Value;
            Connect_Button.Enabled = false;
            SAVE.Enabled = false;
            Retrieve_Button.Enabled = false;
        }


        private void InitializeControllers()
        {
            rad_flexiC1.Checked = true;

            if (_manager.Count == 0)
            {
                _manager.Add(new DimmerLight(ControllerType.Controller1, 10, "COM1"));
                _manager.Add(new DimmerLight(ControllerType.Controller2, 20, "COM1"));
            }

            _currentController = (rad_flexiC1.Checked) ? 0 : 1;
        }

        private void LoadSettings()
        {

            try
            {
                _currentController = (rad_flexiC1.Checked) ? 0 : 1;  //Controller checked ? 0 OR 1 

                DutyCycle_Trackbar.Value = _manager[_currentController].Intensity; // Writes saved value from settings.
                CBPortName.SelectedItem = _manager[_currentController].ComPort;
                DutyCycle_Trackbar.Value = _manager[_currentController].Intensity;

                _isLoading = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
       
        private void FuncGetPortNames()
        {
            string[] portNames;

            CBPortName.Items.Clear();
            portNames = SerialPort.GetPortNames();
            foreach (string namePort in portNames)
            {
                CBPortName.Items.Add(namePort);
            }
        }
        private void ComPortSettings_Filled(object sender, EventArgs e) // automatic selection of ports 

        {
            if (CBPortName.SelectedItem != null)
            {
                serialPort1.Close();
                serialPort1.PortName = CBPortName.SelectedItem.ToString();
                serialPort1.BaudRate = 115200;
                serialPort1.DataBits = 8;
                serialPort1.Parity = Parity.None;
                serialPort1.NewLine = "\r\n";

                try
                {
                    serialPort1.Open();
                    MessageBox.Show("Serial Port Opened Successfully!", "Connection Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Connect_Button.Enabled = true;
                }
                catch (Exception ex) 
                {
                    MessageBox.Show(ex.Message, "ERROR!");
                    serialPort1.Close();
                }

            }
        }

        private void DutyCycle_Trackbar_Scroll(object sender, EventArgs e)
        {
            DutyCycle_Numeric.Value = DutyCycle_Trackbar.Value;
            DutyCycle_Value = DutyCycle_Trackbar.Value;
        }

        private void DutyCycle_Numeric_ValueChanged(object sender, EventArgs e)
        {
            DutyCycle_Trackbar.Value = (int)DutyCycle_Numeric.Value;
            DutyCycle_Value = (int)DutyCycle_Numeric.Value;
        }

        private void SAVE_Click(object sender, EventArgs e)
        {
            serialPort1.DiscardOutBuffer();
            serialPort1.DiscardInBuffer();
            while (serialPort1.BytesToWrite != 0) ;
            serialPort1.WriteLine("SAVE");
            Act_Logs_Update("TX: SAVE");
            Save_Retrieve_Flag = true;
        }

        private void Retrieve_Button_Click(object sender, EventArgs e)
        {
            serialPort1.DiscardOutBuffer();
            serialPort1.DiscardInBuffer();
            while (serialPort1.BytesToWrite != 0) ;
            serialPort1.WriteLine("REQ");
            Act_Logs_Update("TX: REQ");
            Save_Retrieve_Flag = true;
        }

        private void Refresh_Ports_Button_Click(object sender, EventArgs e)
        {
            FuncGetPortNames();
        }

        private void Connect_Button_Click(object sender, EventArgs e)
        {
            if (PIC_Connected_Flag == false)
            {

                serialPort1.DiscardOutBuffer();
                serialPort1.DiscardInBuffer();
                while (serialPort1.BytesToWrite != 0);
                serialPort1.WriteLine("CONNECT");
                Act_Logs_Update("TX: CONNECT");
                Software_Connect_Flag = true;
                
            }
            else
            {

                serialPort1.DiscardOutBuffer();
                serialPort1.DiscardInBuffer();
                while (serialPort1.BytesToWrite != 0) ;
                serialPort1.WriteLine("DISCONNECT");
                Act_Logs_Update("TX: DISCONNECT");
                Software_Connect_Flag = false;

            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                serialDataReceive = serialPort1.ReadLine();
                string cleanedData = serialDataReceive.Trim().ToUpper();  // Removes spaces and normalizes case

                if (!(cleanedData.Contains("DONE") || cleanedData.StartsWith("T:")))
                {
                    Act_Logs_Update("RX:" + serialDataReceive);
                    Console.WriteLine("LOGGED: " + serialDataReceive);
                }
                else
                {
                    Console.WriteLine("SKIPPED: " + serialDataReceive);
                }

                Invoke(new MethodInvoker(Serial_Receive_Function));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Received Error");
            }

        }
        private void Serial_Receive_Function() // 
        { 
            try
            {
                // Check for valid "Connected" string
                if (serialDataReceive.Contains("Connected"))
                {
                    PIC_Connected_Flag = true;
                    SAVE.Enabled = true;
                    Retrieve_Button.Enabled = true;
                    Connect_Button.Text = "Disconnect";
                    Connect_Button.BackColor = Color.Firebrick;
                    Function_SerialData_DutyCycle();
                }
                // Check for valid "Disconnected" string
                else if (serialDataReceive.Contains("Disconnected"))
                {
                    PIC_Connected_Flag = false;
                    Retrieve_Button.Enabled = false;
                    SAVE.Enabled = false;
                    Connect_Button.Text = "Connect";
                    Connect_Button.BackColor = Color.SteelBlue;
                }
                // Check for "DONE" string
                else if (serialDataReceive.Contains("DONE"))
                {
                    Function_SerialData_DutyCycle();
                }
                // Check for sensor data, starts with "T:"
                else if (serialDataReceive.StartsWith("T:"))
                {
                    ParseSensorData(serialDataReceive);
                }
                else if (serialDataReceive.StartsWith("Duty Cycle"))
                {
                    this.Invoke(new Action(() => Process_Request_Data(serialDataReceive)));
                }
                else if (serialDataReceive.Contains("DATA IS SAVED!") && !serialDataReceive.Contains("ALREADY"))
                {
                    Act_Logs_Update("SAVE RESULT: Successfully");
                    Save_Retrieve_Flag = false;
                }
                else if (serialDataReceive.Contains("DATA IS ALREADY SAVED!"))
                {
                    Act_Logs_Update("SAVE RESULT: Data is Already Saved!");
                    Save_Retrieve_Flag = false;
                }
                else if (serialDataReceive.Contains("TRY AGAIN!"))
                {
                    Act_Logs_Update("SAVE RESULT: TRY AGAIN!");
                    Save_Retrieve_Flag = false;
                }
                // Handle any unexpected or garbage data
                else
                {
                    // Optionally log garbage data or show an error message
                    Act_Logs_Update("RX: Garbage Data:" + serialDataReceive);
                    
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions and avoid crashing the program
                MessageBox.Show("Error in receiving serial data: " + ex.Message);

                // Clear the buffer on error to prepare for the next valid data
                serialDataReceive = string.Empty; // or reset your buffer here if using a different type
                                                  // Optionally clear other buffers, e.g., receiveBuffer or tempBuffer
            }
        }
        private void Function_SerialData_DutyCycle()
        {
            if(PIC_Connected_Flag == true && Software_Connect_Flag == true && Save_Retrieve_Flag == false)
            {
                serialDataSend = "D:" + DutyCycle_Value;
                serialPort1.WriteLine(serialDataSend);
                if (DutyCycle_Value != lastDutyCycleValue)
                {
                    Act_Logs_Update("TX:" + serialDataSend);
                    lastDutyCycleValue = DutyCycle_Value;
                }
            }
        }
        private void ParseSensorData(string data)
        {
            if (PIC_Connected_Flag == true && Software_Connect_Flag == true && Save_Retrieve_Flag == false)
            {
                try
                {
                    // Split the data (e.g., "T:2.78,V:12.22,A:120.23")
                    string[] parts = data.Split(new char[] { ',', ':' });

                    if (parts.Length == 6) // Expected format: "T:value,V:value,A:value"
                    {
                        float temperature = float.Parse(parts[1]);
                        float voltage = float.Parse(parts[3]);
                        float current = float.Parse(parts[5]);

                        // Display values in corresponding text boxes or labels
                        Voltage_TextBox.Text = voltage.ToString("F2");
                        Current_TextBox.Text = current.ToString("F2");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error parsing data: " + ex.Message, "Parsing Error");
                }
            }
        }
        private void Process_Request_Data(string data)
        {
            Match match = Regex.Match(data, @"\d+");

            if (match.Success)
            {
                int dutyCycle = int.Parse(match.Value);
                
                // Check if the value is within range
                if (dutyCycle < DutyCycle_Trackbar.Minimum || dutyCycle > DutyCycle_Trackbar.Maximum)
                {
                    MessageBox.Show($"Value {dutyCycle} is out of range! Must be between {DutyCycle_Trackbar.Minimum} and {DutyCycle_Trackbar.Maximum}.",
                                    "Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Stop further processing (DO NOT update UI)
                }

                // Show confirmation message
                Act_Logs_Update("Extracted Duty Cycle:" + dutyCycle);
                // Update TrackBar
                DutyCycle_Trackbar.Value = dutyCycle;

                // Update NumericUpDown
                DutyCycle_Numeric.Value = dutyCycle;
                Save_Retrieve_Flag = false;
            }
            else
            {
                MessageBox.Show("No number found in received data!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void Act_Logs_Update(string customMessage)
        {
            if (this.InvokeRequired)
            {
                // If we are not on the UI thread, invoke the method on the UI thread
                this.Invoke(new Action<string>(UpdateLogTextBox),customMessage);
            }
            else
            {
                // If we are already on the UI thread, directly update the TextBox
                UpdateLogTextBox(customMessage);
            }
        }
        private void UpdateLogTextBox(string customMessage)
        {
            // Limit number of lines
            if (ACTLOGS_TextBox.Lines.Length >= MaxLines)
            {
                var lines = ACTLOGS_TextBox.Lines.ToList();
                lines.RemoveAt(0); // Remove the oldest line
                ACTLOGS_TextBox.Lines = lines.ToArray();
            }

            // Move cursor to end before appending
            ACTLOGS_TextBox.SelectionStart = ACTLOGS_TextBox.TextLength;
            ACTLOGS_TextBox.SelectionLength = 0;

            //Check the start of the message and change color accordingly
            if (customMessage.StartsWith("RX:"))
            {
                ACTLOGS_TextBox.SelectionColor = Color.Red;
            }
            else if (customMessage.StartsWith("TX:"))
            {
                ACTLOGS_TextBox.SelectionColor = Color.Green;
            }
            else
            {
                ACTLOGS_TextBox.SelectionColor = Color.Black;
            }
            //Append the new message
            ACTLOGS_TextBox.AppendText(customMessage + Environment.NewLine);
            // Auto scroll to the bottom
            ACTLOGS_TextBox.ScrollToCaret();
            // Reset the selection color to default
            ACTLOGS_TextBox.SelectionColor = ACTLOGS_TextBox.ForeColor;
        }

        private void Radio_Controller1(object sender, EventArgs e)
        {

        }

        private void Check_Controller2(object sender, EventArgs e)
        {

        }
    }
}
