using AForge.Video.DirectShow;
using CPEI_MFG;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TE_MFG.Core.Config;
using TE_MFG.Core.Models;
using TE_MFG.Infrastructure;

namespace TE_MFG
{
    public partial class TE_MFG : Form
    {
        CmdMessage m_pAdbCMD;
        [DllImport("user32.dll", EntryPoint = "keybd_event")]
        private static extern int keybd_event
            (
           byte bVk,
           byte bScan,
           int dwFlags,
           int dwExtraInfo
            );
        //add in 20180622
        public struct InfoLog
        {
            public string key1;
            public string key2;
            public string key3;
            public string key4;
            public string key5;
            public string key6;
            public string key7;
            public string key8;
            public string key9;
            public string key10;
            public string key11;
            public string key12;
            public string key13;
            public string key14;
            public string key15;
            public string key16;
            public string key17;
            public string key18;
            public string key19;
            public string key20;
            public string key21;
        }
        InfoLog infoLog;

        string startTime = DateTime.Now.ToString("yyyyMMddHHmmss");


        string Rs485re = "";
        string Rs232re = "";
 
        private FilterInfoCollection videoDevices;
        private CameraDevices videoSourcePlayer;
        public string Log_path;
        public string Log_600ipath;

        public bool passgolden = false;
        public bool failgolden = false;
        public int GoldenStatue;
        public string fileText;
        public string path_600i;
        public bool flag_country = false;
        public bool flag_final_600i = false;   //600i 测试标志，true为已测600i
        public string NE6K_summary_log;
        public string NE6K_log;
        public bool flag_FTUtest = false;
        public bool flag_burnfail = false;


        //------program in this area---------------------------------------------------------------------------------------------//

        private void OpenCTS()
        {

        }


        //Putty open SSH




        delegate void SetTextCallbackTextBox1(string text);
        private void SetTextMac(string text)
        {
            // InvokeRequired required compares the thread ID of the
            // calling thread to the thread ID of the creating thread.
            // If these threads are different, it returns true.
            if (this.textBox1.InvokeRequired)
            {
                SetTextCallbackTextBox1 d = new SetTextCallbackTextBox1(SetTextMac);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.textBox1.Text = text;
            }
        }

        private bool Load_CTS()//Load DUT,Power On DUT,Check DUT Status
        {
            bool bStatus = false;





            //========check if need golden test =========
            /*    if (stpInfo.station == "FT8" && rb_SfisON.Checked)
                {

                    GoldenStatue = Golden_ReadPSN();
                    TE_golden_Time();
                    if (bSendEMP)
                    {
                        if (GoldenStatue == 1)
                        {

                            TestMain_CTS();

                        }
                        else if (GoldenStatue == 2)
                        {

                            TestMain_CTS();
                        }
                        else
                        {
                            while (true)
                            {
                                if (passgolden)
                                {
                                    MessageBox.Show("请使用PASS golden 校验机台 ");
                                }
                                else if (failgolden)
                                {
                                    MessageBox.Show("请使用FAIL golden 校验机台 ");
                                }
                            }
                        }
                    }

                }*/
            //========check if need golden test =========
  
            //Trun off the SFIS to test
            if (rb_SfisOff.Checked)
            {
                bStatus = true;
            }
            if (!this.CheckParamPreStart())
            {
                SetStatusFlag(STATUSFLAG.STANDBY);

            }
            //Trun on the SFIS to TEST
            //Trun on the SFIS to TEST
            if (rb_SfisON.Checked)
            {
                if (CheckCondition.IsFailedTimeOutOfSpec)
                {
                    MessageBox.Show($"Máy đã fail quá {CheckCondition.GetSpec} lần.\r\n Vui lòng gọi TE online");
                    SetStatusFlag(STATUSFLAG.STANDBY);
                    
                }
                //send to sfis
                string cmd;
                cmd = "SYANTE5";
                cmd = string.Format("{0}END\r\n", cmd.PadRight(20));
                if (serialPort_SFIS_SendAndWaitResult(cmd, 20, "PASS"))
                {
                    string strSend = curTestInfo.scanMAC;
                    if (stpInfo.SfisMode == 1)
                    {
                        Thread.Sleep(1500);
                        //cmd = string.Format("{0}END\r\n", strSend.PadRight(30));
                        cmd = string.Format("{0}{1}{2}{3}END\r\n", strSend.PadRight(25), strSend.PadRight(12), stpInfo.Station.PadRight(25), stpInfo.StationNo.PadRight(25));
                        if (serialPort_SFIS_SendAndWaitResult(cmd, 10, "PASS"))
                        {
                            string sfcmode = curTestInfo.m_sSfcRecv.Substring(37, 25).ToString().Trim();
                            // string szStation = curTestInfo.m_sSfcRecv.Substring(110, 10).Trim().ToUpper();
                            string szPSN = curTestInfo.m_sSfcRecv.Substring(0, 25).Trim().ToUpper();
                            //curTestInfo.dutMO = curTestInfo.m_sSfcRecv.Substring(30 + 15 + 15 + 15 + 25, 10).Trim().ToUpper();
                            // string sfcmode = curTestInfo.m_sSfcRecv.Substring(37, 25).ToString().Trim();
                            // curTestInfo.dutMO = curTestInfo.m_sSfcRecv.Substring(25 + 12 + 25, 10).Trim().ToUpper();
                            if (sfcmode == stpInfo.Model)
                            {
                                if (szPSN == textBox1.Text.Substring(0, 12).ToUpper())
                                {
                                    bStatus = true;
                                }
                                else
                                {
                                    MessageBox.Show("MAC不匹配");
                                    endInfo.ErrorCode = "SFC1FF";
                                    bStatus = false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("机种名不匹配\r\nModel name khong chinh xac!!!");
                                bStatus = false;
                                endInfo.ErrorCode = "MODELF";
                            }
                        }

                        else
                        {
                            // string wip_R = curTestInfo.m_sSfcRecv.Substring(169, 9).ToString().Trim();
                            if (curTestInfo.m_sSfcRecv.Contains("WIP:R_FT1"))
                            {
                                MessageBox.Show("SN " + curTestInfo.scanMAC + " da bi !!!R_FT1");
                                bStatus = false;
                            }
                            else if (curTestInfo.m_sSfcRecv.Contains("CHECK_OUT") || curTestInfo.m_sSfcRecv.Contains("NHUNG DANG TEST LAI TRAM"))
                            {
                                MessageBox.Show("Trang thai SN " + curTestInfo.scanMAC + " khong phai tram " + stpInfo.Station + "");
                                bStatus = false;
                            }
                            else
                            {
                                bStatus = false;
                                while (true)
                                {
                                    MessageBox.Show("Trang thai ban khong chinh xac, co the ban bi R-FT1 hoac CHECK_IN or CHECK_Out, Vui long kiem tra terminnal");
                                }
                            }

                        }
                    }

                    //==others mode
                    else
                    {
                        bStatus = false;
                        SetTestMessage("Set SFC mode Error,Please call TE to check\r\n");
                        MessageBox.Show("Set SFC mode Error,Please call TE to check");
                    }

                }
                else
                {
                    bStatus = false;
                }
            }

            return bStatus;
        }
        //========================================//

        //========================================//



        private bool TestMain_CTS()//Test
        {


            startTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            bool bStatus = false;
            if (stpInfo.Station == "FT1")
            {
                //       MessageBox.Show("请先接上两个陪测灯泡，然后点击确定");
                SetTestMessage("Start FT1 Test\r\n");
                Delete_FTU_Log();
                Delete_FTUtemp();

                bStatus = DetectDevices("192.168.1.20");
                if (bStatus)
                {
                    bStatus = FTU_Test();
                    if (bStatus)
                    {
                        bStatus = Check_Items();
                    }
                    else
                    {
                        bStatus = Catch_ErrorCode();
                        bStatus = false;
                    }
                    if (ftp_savelogs(bStatus))
                    {
                        string result = "";
                        if (bStatus)
                        {
                            result = "PASS";

                        }
                        else
                        {
                            result = "FAIL";
                        }
                        string[] log_cal = Directory.GetFiles(stpInfo.LogCal, "*.bin");
                        string[] log_cal1 = Directory.GetFiles(stpInfo.LogCal, "*.xlsx");
                        if (log_cal.Length != 0)
                        {
                            foreach (string logbin in log_cal)
                            {
                                if (logbin.Contains(curTestInfo.scanMAC) && System.IO.Path.GetFileName(logbin).Contains("Cal"))
                                {
                                    deleteFTPLogCAL(logbin, result, "_CAL.bin");
                                }
                            }
                        }
                        if (log_cal1.Length != 0)
                        {
                            foreach (string logxlxs in log_cal1)
                            {
                                if (logxlxs.Contains(curTestInfo.scanMAC) && System.IO.Path.GetFileName(logxlxs).Contains("Cal"))
                                {
                                    deleteFTPLogCAL(logxlxs, result, "_CAL.xlsx");
                                }
                                if (logxlxs.Contains(curTestInfo.scanMAC) && System.IO.Path.GetFileName(logxlxs).Contains("Val"))
                                {
                                    deleteFTPLogCAL(logxlxs, result, "_Val.xlsx");
                                }
                            }
                        }
                    }
                    else
                    {
                        while (true)
                        {
                            MessageBox.Show("Save log FTU SFTP to sever FAIL");
                        }
                    }



                }
                else
                {
                    bStatus = false;
                    endInfo.ErrorCode = "EthEth";
                    SetTestMessage("Ping 192.168.1.20 Fail \r\n");
                }




                //if (flag_burnfail)
                //{


                //    try
                //    {
                //        string file = "";
                //        string strTime_Now = System.DateTime.Now.ToString("yyyy-MM-dd");
                //        string log_burnPath = @".\\" + stpInfo.logBURN;
                //        string[] fileListburn = Directory.GetFiles(log_burnPath, "*.tar.gz");
                //        Thread.Sleep(1500);
                //        if (fileListburn.Length != 0)
                //        {
                //            foreach (string ftufilename in fileListburn)
                //            {
                //                file = ftufilename;
                //                ftp_saveUNASPRO_burnlog(bStatus, file);// 存储老化log

                //            }
                //        }
                //        else
                //        {
                //            while (true)
                //            {
                //                MessageBox.Show("没有老化log", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                //            }
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        SetText(ex.ToString());
                //        SetTestMessage("无老化log");
                //        while (true)
                //        {
                //            MessageBox.Show("没有老化log", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                //        }
                //    }


                //}

            }


            return bStatus;
        }


        public void prompt_box()
        {
            bool LED_result = false;
            bool flag_600i1 = true;
            bool flag_600i2 = true;
            bool result_600i = false;

            bool LCMB_flag = true;
            bool LCMG_flag = true;
            bool LCMR_flag = true;
            bool LCMW_flag = true;
            bool LED_HDD = true;
            bool LCMF_flag = true;
            bool LCMA_flag = true;
            bool RPSB_flag = true;
            //bool LCMB_CMD = true;
            //bool LCMG_CMD = true;
            //bool LCMR_CMD = true;
            //bool LCMW_CMD = true;
            //bool LCMF_CMD = true;
            //bool LCMA_CMD = true;
            //bool RPSB_CMD = true;
            IntPtr hPOE;
            bool flag_close_obscura = true;
            IntPtr hFTU;
            string log_temPath = @".\\" + stpInfo.LogTem;
            string FTUtemp_Path = @"D:\\FTUtemp.log";
            string[] fileListtem = Directory.GetFiles(log_temPath, "*.log");
            Thread.Sleep(1000);
            do
            {

                if (log_temPath.Length != 0)
                {
                    foreach (string ftutem in fileListtem)
                    {
                        if (ftutem.Contains(curTestInfo.scanMAC))
                        {

                            File.Copy(ftutem, FTUtemp_Path, true);
                            if (File.Exists(FTUtemp_Path))
                            {
                                FileStream fs;
                                fs = new FileStream(FTUtemp_Path, FileMode.Open, FileAccess.Read);
                                StreamReader SR_tmp = new StreamReader(fs);
                                fileText = SR_tmp.ReadToEnd();
                                SR_tmp.Close();
                                SR_tmp.Dispose();


                            }
                            //Please CLOSE the camera obscura
                            if (flag_close_obscura)
                            {
                                if (
                                    fileText.Contains("Please CLOSE the camera obscura"))
                                {

                                    //hMessage MShow = new hMessage();
                                    //MShow.Show_string("Please connect PDs with port 1,2,3,4\r\nVui long cam day 1 2 3 4 vao port 1,2,3,4");
                                    //MessageBox.Show("Please CLOSE the camera obscura\r\nVui long dong hop box lai\r\nSau do an OK", "Thong Bao", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                    //Thread.Sleep(500);
                                    IntPtr hTemp = new WindowControl().GetMainWindow(null, stpInfo.FtuWindow);
                                    Thread.Sleep(100);
                                    new WindowControl().RaiseWindowProcess(hTemp);
                                    Thread.Sleep(100);
                                    new WindowControl().SetWindowMaximize(hTemp);
                                    Thread.Sleep(200);
                                    hPOE = new WindowControl().GetMainWindow(null, "Instruction");
                                    Thread.Sleep(200);
                                    new WindowControl().RaiseWindowProcess(hPOE);
                                    new WindowControl().SetWindowToTop(hPOE);
                                    Thread.Sleep(200);
                                    keybd_event((byte)Keys.Tab, 0, 0, 0);
                                    Thread.Sleep(20);
                                    keybd_event((byte)Keys.F2, 0, 2, 0);
                                    Thread.Sleep(20);
                                    keybd_event((byte)Keys.Space, 0, 0, 0);
                                    Thread.Sleep(20);
                                    keybd_event((byte)Keys.Space, 0, 2, 0);
                                    flag_close_obscura = false;

                                }
                            }

                            /*
                            if (fileText.Contains("Does LCM light blue?") && LCMB_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);
                                LED_result = COM_LED_SendAndWaitResult("LCMB", 10, "LCMBOK");
                                //      new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);
                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(646, 406);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(727, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮橙燈\r\n是則點擊yes，否則點擊no", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LCMB_flag = false;
                            }
                            else if (fileText.Contains("Does LCM light green?") && LCMG_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                Thread.Sleep(1500);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_result = COM_LED_SendAndWaitResult("LCMG", 10, "LCMGOK");
                                //       new WindowControl().ClickTarget(471, 459);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1000);
                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(644, 406);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(736, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LCMG_flag = false;
                            }
                            else if (fileText.Contains("Does LCM light red?") && LCMR_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_result = COM_LED_SendAndWaitResult("LCMR", 10, "LCMROK");
                                //      new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);

                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(654, 406);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(733, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LCMR_flag = false;
                            }
                            else if (fileText.Contains("Is all HDD faluty LEDs turn to orange ?") && LED_HDD == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_HDD = COM_LED_SendAndWaitResult("HDDA", 10, "HDDAOK");
                                //      new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);

                                if (LED_HDD)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(584, 406);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(788, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LED_HDD = false;
                            }
                            else if (fileText.Contains("Does LCM light white?") && LCMW_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_result = COM_LED_SendAndWaitResult("LCMW", 10, "LCMWOK");
                                //     new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);

                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(646, 406);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(732, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LCMW_flag = false;
                            }
                            else if (fileText.Contains("Does LCM light black?") && LCMF_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_result = COM_LED_SendAndWaitResult("LCMF", 10, "LCMFOK");
                                //     new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);

                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(647, 405);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(732, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LCMF_flag = false;
                            }
                            else if (fileText.Contains("Is LCM alignment good?") && LCMA_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_result = COM_LED_SendAndWaitResult("LCMA", 10, "LCMAOK");
                                //       new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);
                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(638, 406);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(741, 405);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                LCMA_flag = false;
                            }
                            else if (fileText.Contains("Does RPS LED both on DUT and USP-RPS turn blue?") && RPSB_flag == true)
                            {
                                hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                do
                                {
                                    hFTU = new WindowControl().GetMainWindow(null, "Work fine?");
                                } while (hFTU == null);
                                new WindowControl().RaiseWindowProcess(hFTU);
                                Thread.Sleep(1500);

                                LED_result = COM_LED_SendAndWaitResult("RPSB", 10, "RPSBOK");
                                //     new WindowControl().ClickTarget(471, 459);
                                Thread.Sleep(1500);

                                if (LED_result)
                                {

                                    //SendKeys.SendWait("y");
                                    new WindowControl().ClickTarget(529, 405);
                                }
                                else
                                {

                                    //SendKeys.SendWait("n");
                                    new WindowControl().ClickTarget(848, 404);
                                }

                                //DialogResult bRet = MessageBox.Show("請查看所有網口是否亮綠燈\r\n是则点Yes，否则点击No", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                //new WindowControl().RaiseWindowProcess(hFTU);
                                //if (bRet == DialogResult.Yes)
                                //{

                                //    SendKeys.SendWait("y");

                                //}
                                //else
                                //{

                                //    SendKeys.SendWait("n");
                                //}

                                RPSB_flag = false;
                            }
                            */

                        }

                    }
                }
            } while (!fileText.Contains("All DONE"));

        }

        public string Get_Filename()
        {


            string log_PathFail = @".\\" + stpInfo.LogFail + "logs\\Fail\\";
            string log_PathPass = @".\\" + stpInfo.LogPass + "logs\\Pass\\";
            string[] fileListPass = Directory.GetFiles(log_PathPass, "*.log");
            Thread.Sleep(1500);
            if (fileListPass.Length != 0)
            {
                foreach (string ftufilename in fileListPass)
                {
                    Log_path = ftufilename;

                }
            }
            string[] fileListFail = Directory.GetFiles(log_PathFail, "*.log");
            Thread.Sleep(1000);
            if (fileListFail.Length != 0)
            {
                foreach (string ftufilename in fileListFail)
                {
                    Log_path = ftufilename;

                }
            }
            return Log_path;
        }

        private void deleteFTPLogCAL(String file, String result, String type)//FTP 0731
        {
            //MessageBox.Show("1");
            string strTime_Now = System.DateTime.Now.ToString("yyyy-MM-dd");
            string strTime_log = System.DateTime.Now.ToString("yyyyMMdd-hhmmss");
            string strTime_log_fail = System.DateTime.Now.ToString("yyyyMMdd-hhmmss");
            string saveLog = "";
            string saveGoldenLog = stpInfo.LocalLog + "\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now;
            string settingFile = ".\\Setup.ini";
            bool bsftp = false;
            bool bFtpPath = false;
            bool bDateTemp = false;
            bool bftp = false;
            string strFtpPath = null;
            IniFile ini = new IniFile(settingFile);

            //  var ftp = new FtpClient("200.166.2.202", "user", "ubnt");
            // ftp.Connect();


            if (this.rb_SfisON.Checked)
            {
                saveLog = stpInfo.LocalLog + "\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now + "\\";
                if (!Directory.Exists(saveLog))
                {
                    Directory.CreateDirectory(saveLog);
                }
                Thread.Sleep(500);
                if (result == "PASS")
                {

                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + type);
                    strFtpPath = saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + type;
                }
                else
                {
                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + type);
                    strFtpPath = saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + type;

                }
            }
            else
            {
                saveLog = stpInfo.LocalLogNoSfc + "\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now + "\\";
                if (!Directory.Exists(saveLog))
                {
                    Directory.CreateDirectory(saveLog);
                }
                Thread.Sleep(500);
                if (result == "PASS")
                {

                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + type);

                }
                else
                {
                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + type);

                }
            }
            string serverLog = "\\UBNT_Test_Logs\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now + "\\";
            SFtp.SFtpTransmit sftp = new SFtp.SFtpTransmit("200.166.2.202", "4422", "user", "ubnt");
            String newFile = file.Substring(0, file.LastIndexOf("\\") + 1);
            FileInfo fi = new FileInfo(file);
            if (this.rb_SfisON.Checked)
            {

                try
                {
                    string destTxt = serverLog;

                    if (result == "PASS")
                    {
                        //ftp.UploadFile(file, destTxt + "PASS" + "_" + Path.GetFileName(file));
                        strFtpPath = saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + type;
                    }
                    if (result == "FAIL")
                    {
                        //ftp.UploadFile(file, destTxt + "FAIL" + "_" + curTestInfo.error_Code + "_" + Path.GetFileName(file));
                        strFtpPath = saveLog + "\\" + result + "_" + curTestInfo.scanMAC.ToString() + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + type;
                    }
                    // fi.MoveTo(newFile);

                    bsftp = sftp.VNUpLoadLogToSftp(strFtpPath, destTxt);
                    Thread.Sleep(500);
                    while (bsftp == false)
                    {
                        MessageBox.Show("Save log Calibration to sever FAIL");
                    }
                }


                catch (Exception ex)
                {
                    while (true)
                    {
                        MessageBox.Show(ex.ToString());
                    }

                }
            }
            File.Delete(file);//FTP 0731


        }
        public bool ftp_savelogs(bool bStatus)
        {

            string result;
            string strTime_Now = System.DateTime.Now.ToString("yyyy-MM-dd");
            string strTime_log = System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string strTime_log_fail = System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string saveLog = "";
            string file;

            file = Get_Filename();

            if (bStatus)
            {
                result = "PASS";

            }
            else
            {
                result = "FAIL";
            }

            string log_PathFail = @".\\" + stpInfo.LogFail + "logs\\Fail\\";
            string log_PathPass = @".\\" + stpInfo.LogPass + "logs\\Pass\\";

            string saveGoldenLog = stpInfo.LocalLog + "\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now;
            string settingFile = ".\\Setup.ini";

            bool bFtpPath = false;
            bool bDateTemp = false;
            bool bftp = false;
            bool bsftp = false;
            string strFtpPath = null;
            IniFile ini = new IniFile(settingFile);
            if (this.rb_SfisON.Checked)
            {
                saveLog = stpInfo.LocalLog + "\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now + "\\";
                if (!Directory.Exists(saveLog))
                {
                    Directory.CreateDirectory(saveLog);
                }
                Thread.Sleep(500);
                if (result == "PASS")
                {
                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanPSN.Substring(0, 12) + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + ".txt");
                }
                else
                {
                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanPSN.Substring(0, 12) + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + ".txt");
                }

            }
            else
            {
                saveLog = stpInfo.LocalLogNoSfc + "\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now + "\\";
                if (!Directory.Exists(saveLog))
                {
                    Directory.CreateDirectory(saveLog);
                }
                Thread.Sleep(500);
                if (result == "PASS")
                {
                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanPSN.Substring(0, 12) + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + ".txt");
                }
                else
                {
                    File.Copy(file, saveLog + "\\" + result + "_" + curTestInfo.scanPSN.Substring(0, 12) + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log_fail + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + ".txt");
                }
            }
            string serverLog = "\\UBNT_Test_Logs\\" + stpInfo.Model + "\\" + stpInfo.StationNo + "\\" + strTime_Now + "\\";
            SFtp.SFtpTransmit sftp = new SFtp.SFtpTransmit("200.166.2.202", "4422", "user", "ubnt");
            String newFile = file.Substring(0, file.LastIndexOf("\\") + 1);
            FileInfo fi = new FileInfo(file);
            // String newFile = file.Substring(0, file.LastIndexOf("\\") + 1);
            if (this.rb_SfisON.Checked)
            {
                try
                {


                    string destTxt = serverLog;

                    if (result == "PASS")
                    {
                        //ftp.UploadFile(file, destTxt + "PASS" + "_" + Path.GetFileName(file));
                        newFile = newFile + result + "_" + curTestInfo.scanPSN.Substring(0, 12) + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log + "_" + curTestInfo.dutMO + ".txt";
                    }
                    if (result == "FAIL")
                    {
                        //ftp.UploadFile(file, destTxt + "FAIL" + "_" + curTestInfo.error_Code + "_" + Path.GetFileName(file));
                        newFile = newFile + result + "_" + curTestInfo.scanPSN.Substring(0, 12) + "_" + stpInfo.Model + "_" + stpInfo.Station + "_" + stpInfo.StationNo + "_" + strTime_log + "_" + curTestInfo.dutMO + "_" + endInfo.ErrorCode + ".txt";
                    }
                    fi.MoveTo(newFile);

                    bsftp = sftp.VNUpLoadLogToSftp(newFile, destTxt);
                    Thread.Sleep(500);
                    while (bsftp == false)
                    {
                        MessageBox.Show("Save the log SFTP to server failed,Please check the connnection to the server!!");
                    }

                }
                catch (Exception ex)
                {
                    SetText(ex.ToString());
                    while (true)
                    {
                        MessageBox.Show("Save the log SFTP to server failed,Please check the connnection to the server!!");
                    }
                }
            }
            File.Delete(file);//FTP 0731
            if (this.rb_SfisOff.Checked)
            {
                bsftp = true;
            }
            return bsftp;
        }

        public bool Catch_ErrorCode()
        {
            bool bStatus = false;

            string log_PathFail = @".\\" + stpInfo.LogFail + "logs\\Fail\\";
            string[] fileListFail = Directory.GetFiles(log_PathFail, "*.log");
            foreach (string file in fileListFail)
            {
                StreamReader SR_tmp = new StreamReader(file);
                StringBuilder sb = new StringBuilder();
                string fileText = SR_tmp.ReadToEnd();

                SR_tmp.Close();
                SR_tmp.Dispose();
                SetTestMessage("\r\n");
                SetTestMessage(fileText);
                getFTUVersion(file);
                if (fileText.IndexOf("2001  Check firmware version            1       0/1") >= 0)
                {
                    bStatus = false;
                    endInfo.ErrorCode = "CVFIRM";
                }
                else if (fileText.IndexOf("4  Check MAC address                 1       0/1") >= 0)
                {
                    bStatus = false;
                    endInfo.ErrorCode = "CMACFF";
                }
                else if (fileText.IndexOf("5  Check BOM revision                1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "CBOMFF";
                }
                else if (fileText.IndexOf("1004  Check burnin result               1       0/1") >= 0)
                {

                    bStatus = false;
                    flag_burnfail = true;
                    endInfo.ErrorCode = "BURNFF";
                }
                else if (fileText.IndexOf("2  Check QR code                     1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "CQRCFF";
                }
                else if (fileText.IndexOf("Fail Items: 176") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "CTEMFF";
                }
                else if (fileText.IndexOf("108  LED MCU version test              1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "LEDVER";
                }
                else if (fileText.IndexOf("110  LED MCU reset pin test (by ssh)    1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "LEDRTP";
                }
                else if (fileText.IndexOf("111  LED MCU light test (by ssh)       1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "LEDRGB";
                }
                else if (fileText.IndexOf("112  LED calibration test (by ssh)     1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "LEDCAL";
                }
                else if (fileText.IndexOf("113  LED validation test (by ssh)      1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "LEDVAL";
                }
                else if (fileText.IndexOf("164  LCM update test                   1       0/1") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "LCMUPD";
                }
                else if (fileText.IndexOf("Fail Items: 600") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "CI2CFF";
                }
                else if (fileText.IndexOf("Fail Items: 625") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "CRPSFF";
                }
                else if (fileText.IndexOf("Fail Items: 128") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "MEMORY";
                }
                else if (fileText.IndexOf("Fail Items: 101") >= 0)
                {

                    bStatus = false;
                    endInfo.ErrorCode = "CLEDFF";
                }



            }
            return bStatus;
        }

        public void getFTUVersion(string file)
        {
            StreamReader SR_tmp = new StreamReader(file);
            StringBuilder sb = new StringBuilder();
            string fileText = SR_tmp.ReadToEnd();
            SR_tmp.Close();
            SR_tmp.Dispose();
            //FTU_Version
            string[] charsToRemove = new string[] { "@", ",", ".", ";", "'", "_", "-" };
            string resultFTU = GetStrBetween2Keys(fileText, stpInfo.FtuTruoc, stpInfo.FtuSau);
            foreach (var c in charsToRemove)
            {
                resultFTU = resultFTU.Replace(c, string.Empty).Trim();
            }
            //Write FTU to Setup.ini
            string settingFile = ".\\Setup.ini";
            if (!File.Exists(settingFile))
            {
                MessageBox.Show("can not find " + settingFile);
                Environment.Exit(0);
            }

            IniFile ini = new IniFile(settingFile);
            ini.WriteString("LC_PARAM", "FTU_Current", resultFTU);
            ////Write FTU to Setup.ini

            stpInfo.FtuCurrent = ini.ReadString("LC_PARAM", "FTU_Current", "");
        }
        public bool Check_Items()
        {
            bool bStatus = false;
            string log_PathPass = @".\\" + stpInfo.LogPass + "logs\\Pass\\";
            string[] fileListPass = Directory.GetFiles(log_PathPass, "*.log");
            foreach (string file in fileListPass)
            {
                StreamReader SR_tmp = new StreamReader(file);
                StringBuilder sb = new StringBuilder();
                string fileText = SR_tmp.ReadToEnd();

                SR_tmp.Close();
                SR_tmp.Dispose();
                SetTestMessage("\r\n");
                SetTestMessage(fileText);


                getFTUVersion(file);
                string strFWVersion;



                if (fileText.IndexOf("Total Test Items: [4, 2, 5, 2001, 1004, 108, 110, 111, 112, 113]") >= 0)
                {
                    if (fileText.IndexOf("Pass Items: 4 2 5 2001 1004 108 110 111 112 113") >= 0)
                    {
                        bStatus = true;
                    }
                    else
                    {
                        bStatus = false;
                        return bStatus;

                    }
                }
                else
                {
                    bStatus = false;
                    endInfo.ErrorCode = "CONFIG";
                    return bStatus;
                }
                if (fileText.IndexOf("rj45_lower_white_intensity=4000") >= 0
                    && fileText.IndexOf("sfp_lower_white_intensity=600") >= 0
         
                    && fileText.IndexOf("valid_powerlevel=80") >= 0)
                {

                }
                else
                {
                    while (true)
                    {

                        MessageBox.Show("Vui long kiem tra spec LED valid_powerlevel, pwm_start,  sfp_lower_white_intensity, rj45_lower_white_intensity");
                    }
                }


            }

            return bStatus;
        }

        public void Delete_FTU_Log()
        {

            string log_PathTemp = @".\\" + stpInfo.LogPass + "logs\\";
            while (Directory.Exists(log_PathTemp))
            {

                Directory.Delete(log_PathTemp, true);
            }
            SetTestMessage("Delete FTU logs ok \r\n");



        }
        public void Delete_FTUtemp()
        {


            string FTUtemp_Path = @"D:\\FTUtemp.log";
            while (File.Exists(FTUtemp_Path))
            {

                File.Delete(FTUtemp_Path);
            }
            SetTestMessage("Delete FTU tem logs ok \r\n");



        }

        public bool FTU_Test()
        {
            bool bStatus = false;
            CmdMessage cmd = new CmdMessage("cmd.exe", false);
            cmd.SendCmd("arp -d");
            cmd.SendCmd($"cd \"./{stpInfo.FtuKill}\" && \"{stpInfo.FtuKill}.exe\" -p=UniFiSwitch --mvc");
            Thread.Sleep(1500);
            IntPtr hTemp = new WindowControl().GetMainWindow(null, stpInfo.FtuWindow);
            while (hTemp == IntPtr.Zero)
            {
                hTemp = new WindowControl().GetMainWindow(null, stpInfo.FtuWindow);
            }
            Thread.Sleep(200);
            new WindowControl().RaiseWindowProcess(hTemp);
            Thread.Sleep(200);
            new WindowControl().SetWindowMaximize(hTemp);
            Thread.Sleep(500);
            // new WindowControl().ClickTarget(206, 200);
            // Thread.Sleep(1000);
            SendKeys.SendWait(curTestInfo.scanPSN);
            Thread.Sleep(1000);
            SendKeys.SendWait("{F2}");

            bStatus = analyserLog();

            return bStatus;

        }

        public bool analyserLog()
        {

            bool bStatus = false;
            string log_PathPass = @".\\" + stpInfo.LogPass + "logs\\Pass\\";
            string log_PathFail = @".\\" + stpInfo.LogFail + "logs\\Fail\\";
            string log_PathTemp = @".\\" + stpInfo.LogPass + "logs\\";


            int i = 0;

            if (!Directory.Exists(log_PathPass))
            {
                Directory.CreateDirectory(log_PathPass);
            }
            if (!Directory.Exists(log_PathFail))
            {
                Directory.CreateDirectory(log_PathFail);
            }
            if (!Directory.Exists(stpInfo.LogCal))
            {
                Directory.CreateDirectory(stpInfo.LogCal);
            }
            while (i == 0)
            {

                string[] fileListPass = Directory.GetFiles(log_PathPass, "*.log");

                string[] log_cal = Directory.GetFiles(stpInfo.LogCal, "*.bin");
                string[] log_cal1 = Directory.GetFiles(stpInfo.LogCal, "*.xlsx");
                Thread.Sleep(500);
                if (fileListPass.Length != 0)
                {
                    foreach (string file in fileListPass)
                    {
                        if (file.Contains(curTestInfo.scanMAC))
                        {

                            Process[] java = Process.GetProcessesByName(stpInfo.FtuKill);
                            java[0].Kill();

                            System.Diagnostics.Process[] cmd = System.Diagnostics.Process.GetProcessesByName("cmd");
                            foreach (System.Diagnostics.Process p in cmd)
                            {
                                p.Kill();
                            }
                            bStatus = true;
                        }
                        else
                        {
                            bStatus = false;

                        }

                    }
                    i = 1;
                    break;

                }
                string[] fileListFail = Directory.GetFiles(log_PathFail, "*.log");
                Thread.Sleep(1000);
                if (fileListFail.Length != 0)
                {
                    foreach (string file in fileListFail)
                    {
                        Process[] java = Process.GetProcessesByName(stpInfo.FtuKill);
                        java[0].Kill();

                        System.Diagnostics.Process[] cmd = System.Diagnostics.Process.GetProcessesByName("cmd");
                        foreach (System.Diagnostics.Process p in cmd)
                        {
                            p.Kill();
                        }
                        bStatus = false;

                    }
                    i = 1;
                    break;
                }

                prompt_box(); //解析FTU\logs路径下的.log ,弹出中文提示框

            }




            return bStatus;
        }

        public string GetStrBetween2Keys(String strBuffer, String strStart, String strEnd)
        {
            if ((strBuffer == "") || (strStart == "") || (strEnd == ""))
                return "";
            if ((strBuffer.IndexOf(strStart) < 0) || (strBuffer.IndexOf(strEnd) < 0))
                return "";
            int nStart = 0, nEnd = 0;
            String strTemp = strBuffer;
            nStart = strTemp.IndexOf(strStart) + strStart.Length;
            if (strEnd == "")
                nEnd = strTemp.Length;
            else
                nEnd = strTemp.IndexOf(strEnd, nStart);
            strTemp = strTemp.Substring(nStart, nEnd - nStart);
            strTemp = strTemp.Trim();

            strTemp = strTemp.Replace("\r", "").Replace("\n", "");
            return strTemp;
        }
  

        private bool Unload_CTS()//Unload DUT,Power off DUT,Send result to SFC
        {
            bool bStatus = false;
            int GoldenStatue;
            bool bGolden;
            try
            {

                //WriteTestResult_ForNokiaLog();
                if (rb_SfisOff.Checked)
                {
                    bStatus = true;

                }
                if (rb_SfisON.Checked)
                {
                    string cmd;
                    //SFC Mode =1
                    if (stpInfo.SfisMode == 1)
                    {
                        //(25)PSN+(12)MAC+(15)BOM+(19)FW+(6)REGION+(15)FCD+(12)STATION                       
                        /* if (curTestInfo.ProcessStatus)
                         {

                             cmd = string.Format("{0}{1}{2}{3}{4}{5}{6}\r\n", curTestInfo.scanMAC.PadRight(25), curTestInfo.scanMAC.PadRight(12), stpInfo.BOMVersion.PadRight(15), stpInfo.FWVersion.PadRight(19), stpInfo.CountryCode.PadRight(6), stpInfo.FCDVersion.PadRight(15), stpInfo.stationNO.PadRight(12, '-'));

                         }
                         else
                         {
                             cmd = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}\r\n", curTestInfo.scanMAC.PadRight(25), curTestInfo.scanMAC.PadRight(12), stpInfo.BOMVersion.PadRight(15), stpInfo.FWVersion.PadRight(19), stpInfo.CountryCode.PadRight(6), stpInfo.FCDVersion.PadRight(15), stpInfo.stationNO.PadRight(12, '-'), endInfo.ErrorCode.PadRight(6, 'F'));
                         }*/
                        if (curTestInfo.ProcessStatus)
                        {
                            cmd = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}\r\n", curTestInfo.scanMAC.PadRight(25), curTestInfo.scanMAC.PadRight(12), stpInfo.BomVersion.PadRight(15), stpInfo.FwVersion.PadRight(25), stpInfo.FcdVersion.PadRight(15), stpInfo.Region.PadRight(26), stpInfo.FtuCurrent.PadRight(30), stpInfo.StationNo.PadRight(12));
                            //cmd = string.Format("{0}{1}{2}{3}{4}{5}{6}\r\n", curTestInfo.scanMAC.PadRight(25), curTestInfo.scanMAC.PadRight(12), stpInfo.BOMVersion.PadRight(15), stpInfo.FWVersion.PadRight(19), stpInfo.CountryCode.PadRight(6), stpInfo.FCDVersion.PadRight(15), stpInfo.stationNO.PadRight(12, '-'));

                        }
                        else
                        {
                            cmd = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}\r\n", curTestInfo.scanMAC.PadRight(25), curTestInfo.scanMAC.PadRight(12), stpInfo.BomVersion.PadRight(15), stpInfo.FwVersion.PadRight(25), stpInfo.FcdVersion.PadRight(15), stpInfo.Region.PadRight(26), stpInfo.FtuCurrent.PadRight(30), stpInfo.StationNo.PadRight(12), endInfo.ErrorCode.Substring(0, 6));
                            // cmd = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}\r\n", curTestInfo.scanMAC.PadRight(25), curTestInfo.scanMAC.PadRight(12), stpInfo.BOMVersion.PadRight(15), stpInfo.FWVersion.PadRight(19), stpInfo.CountryCode.PadRight(6), stpInfo.FCDVersion.PadRight(15), stpInfo.stationNO.PadRight(12, '-'), endInfo.ErrorCode.PadRight(6, 'F'));
                        }
                        if (serialPort_SFIS_SendAndWaitResult(cmd, 20, "PASS"))
                        {
                            bStatus = true;
                        }
                        else
                        {
                            bStatus = false;
                        }
                    }

                    //===others SFC mode
                    else
                    {
                        bStatus = false;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("SFIS 通信異常：" + ex.Message);
            }

            return bStatus;
        }


        //--------------------------------------------------------------------------------------------------------------------------------//
        #region Statement
        private StationInfo stpInfo = new StationInfo();

        //private StationInfo stpInfo = new StationInfo();
        enum STATUSFLAG
        {
            RUN = 0,
            PASS = 1,
            FAIL = 2,
            ERROR = 3,
            STOP = 4,
            STANDBY = 5,
            RESCAN = 6,
        }

        //Nustream info
        public struct NUSTREAMINFO
        {
            public string logPath;
            public string modelName;
            public string logName;
            public IntPtr hAPMPT;

        }
        NUSTREAMINFO nustreamInfo;


        public struct TESTINFO
        {
            public string sfcPanel;
            public string sfcPSN_Start;
            public string sfcPSN_End;
            public string sfcPSN;
            public string sfcCSN;
            public string sfcIMEI;
            public string sfcMEID;
            public string sfcFW;
            public string sfcEUI;
            public string dutPSN;
            public string dutMAC;
            public string dutCSN;
            public string dutIMEI;
            public string dutMEID;
            public string dutWIFIMAC;
            public string dutBTMAC;

            public string sfcBTMAC;

            public string scanCSN;

            public string scanPSN;
            public string scanMAC;
            public string lastPSN;

            public string StationNO;
            public string dutQRCode;
            public string dutBOM;
            public string dutFCD;
            public string dutFW;
            public string dutMO;

            public bool rescan;
            public int cycleTime;
            public int passNum;
            public int failNum;

            public bool bNeedRunIn;

            public bool onTest;
            public bool sfcReply;

            public string laserRecv;
            public string softRecv;
            public string csvLog;
            public string fixRecv;
            public string usbFixRecv;
            public string sockMsg;

            public string comDutRecv;
            public string comLedTestRecv;
            public string m_sSfcRecv;
            public string m_COM_LEDRecv;
            public bool bLoopTest;
            public bool ProcessStatus;
            public int nLoopPass;
            public int nLoopFail;
            public float nLoopRetest;

            public string dutMainCamera;
            public string dutSubCamera;
            public string dutTP;
            public string[] csvLogContent;
            public string[] testitem_csvLogContent;
            public string[] oracleLogContent;

            public int nWaitSFC;



            //==============SFC info================================//
            public string sfcModel;
            public string sfcYPSerialNum;
            public string sfcMAC;
            public string sfcSSID2g;
            public string sfcSSID5g;
            public string sfcPassword;
            public string sfcHWVer;
            public string sfcImver;
            public string sfcProqDate;
            public string sfcFactoryCode;
            public string sfcICS;
            public string sfcOpertorID;
            public string sfcUsername;
            //========SFC info for FII Basic ===================//
            public string sfcWiFi2GMac;
            public string sfcWiFi5GMac;
            public string sfcEthernetMac;
            public string sfcBTMac;
            public string sfcIMEIMac;
            public string FIIBTTrim;
            public string sfcBLEMac;
            public string FWVer;
            public string comDutRecv16;
            //public string sfcCSN;


        }
        TESTINFO curTestInfo;
        //public struct ENDINFO
        //{
        //    public bool Finished;
        //    public bool Result;
        //    public bool Resultpass;
        //    public bool Resultfail;
        //    public bool Resultgolden;
        //    public string ErrorCode;
        //}
        //ENDINFO endInfo;

        private EndInfo endInfo = new EndInfo();

        private Thread workThread;
        #endregion

        #region Global_Variable
        int useTimePerItem = 0;//用於統計每個測試項測試所需要的時間
        int nFailNum;
        #endregion

        #region Init_PreStart_Functions

        private void LoadLocalSetting() {

            // ── Bộ đếm ─────────────────────────────────────────────────────
            EnsureCountFile(".\\Count.dat");
            Core.Config.CountSettings.Load();

            var cnt = Core.Config.CountSettings.Instance;
            stpInfo.PowerConnectNum = cnt.PowerConnectNum;
            stpInfo.RJ45Num = cnt.Rj45Num;
            stpInfo.ContinueFailNum = cnt.ContinueFailNum;

            // ── Setup config ────────────────────────────────────────────────
            if (!System.IO.File.Exists(GetSetupFilePath()))
            {
                System.Windows.Forms.MessageBox.Show("can not find " + GetSetupFilePath());
                System.Environment.Exit(0);
            }

            Core.Config.AppSettings.Load();


            // Ghi Station & StationNO ngay khi load (giống code cũ)
            //Core.Config.AppSettings.Instance.Station = "FT1";
            Core.Config.AppSettings.Instance.StationNo = stpInfo.Hostname;
            Core.Config.AppSettings.Save();

            // ── Ánh xạ sang stpInfo (giữ nguyên để các chỗ dùng stpInfo không cần sửa ngay) ──
            var cfg = Core.Config.AppSettings.Instance;


            // ── Serial ports (giữ nguyên logic cũ) ─────────────────────────
            if (stpInfo.DutCom.Length > 3)
            {
                try
                {
                    this.serialPort_DUT.PortName = stpInfo.DutCom;
                    this.serialPort_DUT.Close();
                    this.serialPort_DUT.BaudRate = 115200;
                }
                catch (System.Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.ToString());
                    System.Environment.Exit(0);
                }
            }
            if (stpInfo.FixCom.Length > 3)
            {
                try
                {
                    this.serialPort_Fixture.PortName = stpInfo.FixCom;
                    this.serialPort_Fixture.Close();
                    this.serialPort_Fixture.BaudRate = 9600;
                    this.serialPort_Fixture.Open();
                }
                catch (System.Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.ToString());
                    System.Environment.Exit(0);
                }
            }

            //InitialSFISCom();
            //InitialCOM_LED();
            LoadUI();

        }

        private void LoadUI()
        {
            label6.Text = AppSettings.Instance.testShiba;
            label_Station.Text= AppSettings.Instance.Station;
            label_StationNO.Text = AppSettings.Instance.StationNo;
            

        }

        // ── Helper ─────────────────────────────────────────────────────────────
        private string GetSetupFilePath()
        {
            // INI mode  → Setup.ini
            // JSON mode → Setup.json
            return ConfigProviderFactory.Mode == ConfigMode.Json
                ? ".\\Setup.json"
                : ".\\Setup.ini";
        }
        private static void EnsureCountFile(string path)
        {
            if (!System.IO.File.Exists(path))
            {
                System.IO.File.Create(path).Dispose();
                System.IO.File.SetAttributes(path, System.IO.FileAttributes.Hidden);
                System.Threading.Thread.Sleep(500);
                if (!System.IO.File.Exists(path))
                {
                    System.Windows.Forms.MessageBox.Show("can not create " + path);
                    System.Environment.Exit(0);
                }
            }
        }


        private void InitializeFormUI()
        {
            bool Exist = true;
            Mutex newMutex = new Mutex(true, "Already", out Exist);
            if (!Exist)
            {
                MessageBox.Show("Test Program already running", "Warning");
            }
            
            

            this.label_Result.Text = "Standby";
            this.label_Result.ForeColor = Color.Blue;
            //this.timer_Count.Enabled = false;
        }
        private void InitializeFormSetting()
        {
            //this.S_Model.Text = stpInfo.model;
            //this.S_Station.Text = stpInfo.station;
            //this.S_StationNO.Text = stpInfo.stationNO;
            //this.S_LocalLogPath.Text = stpInfo.localLog;
            //this.S_ServerLogPath.Text = stpInfo.serverLog;
            //this.S_ServerProgramPath.Text = stpInfo.serverProgram;
            //this.S_ServerMOCPath.Text = stpInfo.serverMOC;
            //this.S_SFISCom.Text = stpInfo.sfisCOM;
            //this.S_DUTCom.Text = stpInfo.dutCOM;
            //this.S_FIXCom.Text = stpInfo.fixCOM;
            //this.S_FWVersion.Text = stpInfo.FWVersion;
            //this.S_FCDVersion.Text = stpInfo.FCDVersion;
            //this.S_BOMVersion.Text = stpInfo.BOMVersion;
        }
        private void InitListView1()
        {
            stpInfo.IpAdd1 = "0.0.0.0";
            stpInfo.IpAdd2 = "0.0.0.0";
            IPHostEntry host;
            host = Dns.GetHostEntry(Dns.GetHostName());
            for (int i = 0; i < host.AddressList.Count(); i++)
            {
                if (host.AddressList[i].IsIPv6LinkLocal) continue;
                if (host.AddressList[i].IsIPv6Multicast) continue;
                if (host.AddressList[i].IsIPv6SiteLocal) continue;
                if (host.AddressList[i].IsIPv6Teredo) continue;
                if (stpInfo.IpAdd1 == "0.0.0.0")
                {
                    stpInfo.IpAdd1 = host.AddressList[i].ToString();
                    continue;
                }
                if (stpInfo.IpAdd2 == "0.0.0.0")
                {
                    stpInfo.IpAdd2 = host.AddressList[i].ToString();
                    break;
                }
            }

            stpInfo.Hostname = Environment.MachineName.Trim();
            //stpInfo.Hostname = stpInfo.Hostname.Substring(0, 12).Trim();
            this.listView1.View = View.Details;
            this.listView1.GridLines = true;
            this.listView1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.listView1.Clear();

            this.listView1.Columns.Add("ItemList", 100, HorizontalAlignment.Left);
            this.listView1.Columns.Add("Value", 100, HorizontalAlignment.Center);
            this.listView1.Items.Add("HostName", 1);
            this.listView1.Items.Add("IPAddress_1", 2);
            this.listView1.Items.Add("IPAddress_2", 3);
            this.listView1.Items.Add("FIX_COM", 4);
            this.listView1.Items.Add("DUT_COM", 5);
            this.listView1.Items.Add("RJ45Num", 6);
            this.listView1.Items.Add("PWR_Connector", 7);
            this.listView1.Items.Add("Continue_Fail", 8);


            this.listView1.Items[0].SubItems.Add(stpInfo.Hostname);
            this.listView1.Items[1].SubItems.Add(stpInfo.IpAdd1);
            this.listView1.Items[2].SubItems.Add(stpInfo.IpAdd2);
            this.listView1.Items[3].SubItems.Add(stpInfo.FixCom);
            this.listView1.Items[4].SubItems.Add(stpInfo.DutCom);
            this.listView1.Items[5].SubItems.Add(stpInfo.RJ45Num.ToString());
            this.listView1.Items[6].SubItems.Add(stpInfo.PowerConnectNum.ToString());
            this.listView1.Items[7].SubItems.Add(stpInfo.ContinueFailNum.ToString());

            this.listView1.Visible = true;

        }
        private void InitialTestSummary()
        {
            listView2.View = View.Details;
            listView2.GridLines = true;
            listView2.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            //listView2.Clear();

            listView2.Columns.Add("Test Name", 150, HorizontalAlignment.Left);
            listView2.Columns.Add("Current Value", 100, HorizontalAlignment.Center);
            listView2.Columns.Add("Low Limit", 100, HorizontalAlignment.Center);
            listView2.Columns.Add("High Limit", 100, HorizontalAlignment.Center);
            listView2.Columns.Add("Result", 100, HorizontalAlignment.Center);
            listView2.Columns.Add("Test Time", 80, HorizontalAlignment.Center);

        }
        private void InitTestInfomation()
        {
            this.groupBox3.Enabled = true;
            this.curTestInfo.nWaitSFC = 0;
            curTestInfo.sfcPanel = "";
            curTestInfo.sfcPSN_Start = "";
            curTestInfo.sfcPSN_End = "";
            this.curTestInfo.sfcIMEI = "";
            this.curTestInfo.sfcMEID = "";
            this.curTestInfo.sfcPSN = "";
            this.curTestInfo.sfcFW = "";
            this.curTestInfo.dutFW = "";
            this.curTestInfo.dutIMEI = "";
            this.curTestInfo.dutMEID = "";
            this.curTestInfo.dutPSN = "";
            this.curTestInfo.dutMAC = "";//new
            this.curTestInfo.scanCSN = "";
            //this.curTestInfo.sfcCSN = "";
            this.curTestInfo.cycleTime = 0;
            this.curTestInfo.onTest = false;
            this.curTestInfo.sfcReply = false;
            this.curTestInfo.m_sSfcRecv = "";
            //this.stpInfo.COM_LED = "";
            this.endInfo.ErrorCode = "";
            this.endInfo.Result = false;
            this.endInfo.ResultPass = false;
            this.endInfo.ResultFail = false;
            this.endInfo.ResultGolden = false;
            this.endInfo.Finished = false;
            this.curTestInfo.csvLog = "";
            this.curTestInfo.bNeedRunIn = true;
            this.curTestInfo.dutMainCamera = "";
            this.curTestInfo.dutSubCamera = "";
            this.curTestInfo.dutTP = "";
            TextBox1Control(true);
            this.textBox1.Text = "";
            this.textBox1.Focus();
            if (!rb_SfisON.Checked)
            {
                button_Start.Enabled = true;
            }
            else
            {
                button_Start.Enabled = true;
            }
        }
        private bool CheckParamPreStart()
        {
            bool bStatus = true;
            //if (stpInfo.continueFailNum >= 3)
            //{
            //    while(true)
            //    {
            //        MessageBox.Show("連續Fail達到3次,請通知on-line TE检查機台");
            //        bStatus = false;
            //    }

            //}
            if (stpInfo.RJ45Num > 4500)
            {
                while (true)
                {
                    MessageBox.Show("水晶头 使用超過4500次,請通知on-line TE更換水晶头,并輸入密碼解鎖");
                    bStatus = false;
                }
            }
            if (stpInfo.PowerConnectNum > 4500)
            {
                while (true)
                {
                    MessageBox.Show("电源线 使用超過4500次,請通知on-line TE更換电源线,并輸入密碼解鎖");
                    bStatus = false;
                }
            }

            return bStatus;

        }
        public TE_MFG()
        {
            InitializeComponent();
            
        }
        private void btnMigrateToJson_Click(object sender, EventArgs e)
        {
            var result = ConfigMigrator.IniToJson(".\\Setup.ini", ".\\Setup.json");

            if (result.Success)
                MessageBox.Show(result.Message, "Migration OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(result.Message, "Migration FAIL", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void TE_MFG_Load(object sender, EventArgs e)
        {
            stpInfo.Hostname = Environment.MachineName.Trim();
            nFailNum = 0;
            //--------------------------Read ScreenInfo----------------------------------------------------------
            int height = Screen.PrimaryScreen.Bounds.Height;
            int width = Screen.PrimaryScreen.Bounds.Width;
            
            LoadLocalSetting();
            AppSettings.Load();
            //if (!stpInfo.stationNO.Contains("USWPM16"))
            //{
            //    while (true)
            //    {
            //        MessageBox.Show("Vui long kiem tra lai ten may tinh la " + stpInfo.stationNO + " khong chinh xac voi chuong trinh hien tai la " + stpInfo.station + "\r\nVui long tim TE online kiem tra ten may tinh theo dinh dang USWPM16" + stpInfo.station + "XX !!!!", "CANH BAO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    }
            //}

            //if (!stpInfo.stationNO.Contains("FT1"))
            //{
            //    while (true)
            //    {
            //        MessageBox.Show("Vui long kiem tra lai ten may tinh la " + stpInfo.stationNO + " khong chinh xac voi chuong trinh hien tai la " + stpInfo.station + "\r\nVui long tim TE online kiem tra ten may tinh theo dinh dang USWPM16" + stpInfo.station + "XX!!!!", "CANH BAO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    }
            //}
            //if (stpInfo.stationNO.Length != 12)
            //{
            //    while (true)
            //    {
            //        MessageBox.Show("Vui long kiem tra lai ten may tinh la " + stpInfo.stationNO + " khong chinh xac voi chuong trinh hien tai la " + stpInfo.station + "\r\nVui long tim TE online kiem tra ten may tinh theo dinh dang USWPM16" + stpInfo.station + "XX!!!!", "CANH BAO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    }
            //}
            InitializeFormUI();
            InitializeFormSetting();
            InitListView1();
            InitialTestSummary();

            //if (stpInfo.Camera_enable.Contains("True"))
            //{

            //    getCamList();
            //    CameraConn(cbbCam1.SelectedIndex);
            //}

            curTestInfo.passNum = stpInfo.TestPassNum;
            curTestInfo.failNum = stpInfo.TestFailNum;

            this.InitTestInfomation();
            UpdateListView = new UPDATELISTVIEW(AddToTestSummary);
            ActiveControl = textBox1;
            pictureBox1.SendToBack();
            //Process p = Process.Start("cmd", "/c net time \\\\10.120.228.106 /set /y");
            OpenCTS();
        }
        #endregion

        #region ResponseFunctions
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string str = textBox1.Text.Trim();
                if (rb_SfisON.Checked)
                {
                    if (str.Length != 19)
                    {
                        this.SetStatusFlag(STATUSFLAG.RESCAN);
                        textBox1.Clear();
                        return;
                    }
                }
                curTestInfo.scanPSN = textBox1.Text.Trim();
                curTestInfo.scanMAC = curTestInfo.scanPSN.Substring(0, 12).ToUpper();
                if (curTestInfo.scanMAC.Length != 12)
                {
                    MessageBox.Show("掃描MAC有誤，請重新掃描", "Warning", MessageBoxButtons.OK);
                    this.SetStatusFlag(STATUSFLAG.RESCAN);
                    textBox1.Clear();
                    return;
                }
                //curTestInfo.scanMAC = textBox1.Text.Trim().ToUpper();
                button_Start.Enabled = false;
                Start_RUN();
            }
        }

        private void button_Start_Click(object sender, EventArgs e)
        {
            button_Start.Enabled = false;
            curTestInfo.scanPSN = textBox1.Text.Trim();

            Start_RUN();
        }
        /*     

            //====使用ccd 获取mac===////
            private void button_Start_Click(object sender, EventArgs e)
            {
                if (!COM_LED.IsOpen)
                {
                    this.COM_LED.Open();
                }
                button_Start.Enabled = false;
                bool bStatus = false;
                bStatus = COM_LED_SendAndWaitResult("QRSN", 7, "OK");
                if (bStatus)
                {
                    curTestInfo.scanPSN = curTestInfo.m_COM_LEDRecv.Substring(0,19).Trim().ToUpper();
                    curTestInfo.scanMAC = curTestInfo.scanPSN.Substring(0, 12).Trim().ToUpper();
                    Start_RUN();
                }
                else{
                    bStatus = false;
                    while(true){
                        MessageBox.Show("请检查ccd环境");
                    }
                }
                SetTestMessage("已获取SN\r\n");

            }
            //====使用ccd 获取mac===////

    */
        private void Start_RUN()
        {
            //this.curTestInfo.onTest = true;
            this.textBox1.Enabled = false;
            this.groupBox3.Enabled = false;


            if (this.cbEnableLoop.Checked)
                this.curTestInfo.bLoopTest = true;
            else
                this.curTestInfo.bLoopTest = false;

            if (!this.CheckParamPreStart())
            {
                SetStatusFlag(STATUSFLAG.STANDBY);
                return;
            }
            SetStatusFlag(STATUSFLAG.RUN);

            workThread = new Thread(Station_Test);
            workThread.Start();
        }
        private void Station_Test()
        {
            endInfo.ErrorCode = "UNK0FF";
            bool bStatus = false;
            bool bTestStatus = false;

            bStatus = Load_CTS();
            if (bStatus)
            {
                this.curTestInfo.onTest = true;

                bTestStatus = TestMain_CTS();

                //curTestInfo.ProcessStatus = bStatus;
                curTestInfo.ProcessStatus = bTestStatus;
                bStatus = Unload_CTS();
            }
            if (!bStatus)
            {
                this.curTestInfo.onTest = false;
                curTestInfo.ProcessStatus = false;

            }

            if (bTestStatus && bStatus)
            {
                endInfo.Result = true;
            }
            else
            {
                endInfo.Result = false;
            }
            endInfo.Finished = true;
            SetTestMessage("Total Test time : " + this.lb_TestTime.Text + "\r\n");
        }
        //=======Check Sum==================//

        //

        //======================================================================================//


        private bool DetectDevices(string IP)
        {
            SetTestMessage(IP + "\r\n");
            bool bPingstatus = false;
            Ping DevicesPing = new Ping();
            PingReply pingReply = DevicesPing.Send(IP);
            DateTime StartTestTime = DateTime.Now;
            DateTime CurrentTime;
            CurrentTime = DateTime.Now;
            TimeSpan timespan = CurrentTime - StartTestTime;
            while (timespan.TotalSeconds < 300 && bPingstatus == false)
            {
                CurrentTime = DateTime.Now;
                timespan = CurrentTime - StartTestTime;
                RunDOSCommand("arp -d");
                pingReply = DevicesPing.Send(IP);
                if (pingReply.Status == IPStatus.Success)
                {
                    bPingstatus = true;
                }
                else
                {
                    bPingstatus = false;
                }
            }


            return bPingstatus;
        }

        private string RunDOSCommand(string command)
        {
            Process pComand = new Process();
            pComand.StartInfo.FileName = "cmd.exe";
            pComand.StartInfo.Arguments = "/c" + command;
            pComand.StartInfo.UseShellExecute = false;
            pComand.StartInfo.RedirectStandardInput = true;
            pComand.StartInfo.RedirectStandardOutput = true;
            pComand.StartInfo.RedirectStandardError = true;
            pComand.StartInfo.CreateNoWindow = true;
            pComand.Start();
            pComand.WaitForExit();
            SetTestMessage(pComand.StandardError.ReadToEnd());
            return pComand.StandardOutput.ReadToEnd();


        }
        #endregion

        #region ShowTestMessageFunctions
        private void AddToTestSummary(string szTestName, string szValue, string szLow, string szHigh, bool bResult, double nTestTime)
        {
            if (this.listView2.InvokeRequired)
            {
                this.Invoke(UpdateListView, new object[] { szTestName, szValue, szLow, szHigh, bResult, nTestTime });
            }
            else
            {
                int iCount = listView2.Items.Count;
                listView2.Items.Add(szTestName, iCount);
                listView2.Items[iCount].SubItems.Add(szValue);
                listView2.Items[iCount].SubItems.Add(szLow);
                listView2.Items[iCount].SubItems.Add(szHigh);
                if (bResult)
                {
                    listView2.Items[iCount].SubItems.Add("PASS");
                    listView2.Items[iCount].ForeColor = Color.Green;
                }
                else
                {
                    listView2.Items[iCount].SubItems.Add("FAIL");
                    listView2.Items[iCount].ForeColor = Color.Red;
                }
                listView2.Items[iCount].SubItems.Add(nTestTime.ToString());
            }
        }
        public delegate void UPDATELISTVIEW(string szTestName, string szValue, string szLow, string szHigh, bool bResult, double nTestTime);
        public UPDATELISTVIEW UpdateListView;
        private void SetTestMessage(string msg, int iColor = 0)
        {
            if (msg.Contains("---") && !msg.Contains("OK"))
            {
                //設置每個Item 開始測試時的時間
                useTimePerItem = string2Int(this.lb_TestTime.Text.Trim().Trim('s'));
            }

            if (msg.Contains("---") && msg.Contains("OK"))
            {
                //所花時間-開始測試的時間
                useTimePerItem = string2Int(this.lb_TestTime.Text.Trim().Trim('s')) - useTimePerItem;
                SetText("Test time : " + useTimePerItem.ToString(), 1);
            }
            string fullmsg = DateTime.Now.ToString("HH:mm:ss") + " " + msg;
            if (msg == null)
                SetText("\n\r");
            else

                SetText(fullmsg, iColor);
        }
        private void SetStatusFlag(STATUSFLAG flag, string errorCode = "")
        {
            switch (flag)
            {
                case STATUSFLAG.RUN:
                    this.curTestInfo.cycleTime = 0;
                    TextBox1Control(false);
                    lb_TestTime.Text = curTestInfo.cycleTime.ToString() + "s";
                    this.label_Result.Text = "Running";
                    this.label_Result.ForeColor = Color.Yellow;
                    this.BackColor = Color.LightSkyBlue;
                    this.richTextBox1.Clear();
                    this.listView2.Items.Clear();
                    timer_Count.Enabled = true;
                    curTestInfo.lastPSN = this.curTestInfo.sfcPSN;
                    this.label_Error.Visible = false;
                    timer_CheckFinish.Enabled = true;
                    return;
                case STATUSFLAG.PASS:
                    this.curTestInfo.onTest = false;
                    nFailNum = 0;
                    this.timer_Count.Enabled = false;
                    this.label_Result.Text = "P A S S";
                    this.label_Result.ForeColor = Color.Green;
                    this.BackColor = Color.LightSkyBlue;
                    this.curTestInfo.passNum++;
                    updateContinueFail(false);
                    endInfo.ResultPass = true;
                    endInfo.ResultFail = false;
                    updateCountNum();
                    if (curTestInfo.bLoopTest)
                    {
                        this.curTestInfo.nLoopPass++;
                        this.loop_Pass.Text = curTestInfo.nLoopPass.ToString();
                    }
                    break;
                case STATUSFLAG.FAIL:
                    this.curTestInfo.onTest = false;
                    this.label_Result.Text = "F A I L";
                    this.label_Result.ForeColor = Color.Red;
                    this.BackColor = Color.LightCoral;
                    this.label_Error.Text = "ErrorCode : \n " + this.endInfo.ErrorCode;
                    this.label_Error.Visible = true;
                    this.timer_Count.Enabled = false;
                    this.curTestInfo.failNum++;
                    updateContinueFail(true);
                    endInfo.ResultFail = true;
                    endInfo.ResultPass = false;
                    updateCountNum();
                    if (curTestInfo.bLoopTest)
                    {
                        this.curTestInfo.nLoopFail++;
                        this.loop_Fail.Text = curTestInfo.nLoopFail.ToString();
                    }
                    break;
                case STATUSFLAG.ERROR:
                    this.label_Result.Text = "ERROR";
                    this.label_Result.ForeColor = Color.Red;
                    this.textBox1.Enabled = true;
                    this.curTestInfo.onTest = false;
                    this.timer_Count.Enabled = false;
                    break;
                case STATUSFLAG.STANDBY:
                    this.label_Result.Text = "Standby";
                    this.textBox1.Enabled = true;
                    this.label_Result.ForeColor = Color.Blue;
                    this.curTestInfo.onTest = false;
                    this.timer_Count.Enabled = false;
                    break;
                case STATUSFLAG.RESCAN:
                    this.label_Result.Text = "Rescan";
                    this.curTestInfo.onTest = false;
                    this.curTestInfo.rescan = false;
                    return;

            }
            InitTestInfomation();
            UpdatePassFailNum();

            if (!this.cbEnableLoop.Checked)
            {
                curTestInfo.bLoopTest = false;
            }
            if (this.curTestInfo.bLoopTest)
            {
                this.txLoopNum.Text = Convert.ToString(int.Parse(txLoopNum.Text) - 1);
                if (int.Parse(txLoopNum.Text) <= 0)
                {
                    this.curTestInfo.nLoopPass = 0;
                    this.curTestInfo.nLoopFail = 0;
                    this.cbEnableLoop.Checked = false;
                    return;
                }
                this.Start_RUN();
            }
        }
        delegate void TextBox1ControlCallback(bool bEnable);
        private void TextBox1Control(bool bEnable)
        {
            if (this.textBox1.InvokeRequired)
            {
                TextBox1ControlCallback d = new TextBox1ControlCallback(TextBox1Control);
                this.Invoke(d, new object[] { bEnable });
            }
            else
            {
                if (bEnable)
                {
                    textBox1.Enabled = false;
                }
                else
                {
                    textBox1.Enabled = false;
                }
            }
        }
        delegate void SetTextCallback(string msg, int iColor = 0);
        private void SetText(string msg, int iColor = 0)
        {
            if (this.richTextBox1.InvokeRequired)
            {
                SetTextCallback d = new SetTextCallback(SetText);
                this.Invoke(d, new object[] { msg, iColor });
            }
            else
            {
                if (iColor == 1)
                {
                    this.richTextBox1.SelectionColor = Color.Blue;
                    this.richTextBox1.SelectionStart = richTextBox1.Text.Length;
                    //this.richTextBox1.SelectedText = msg + Environment.NewLine;
                    this.richTextBox1.SelectedText = msg;
                }
                else if (iColor == 2)
                {
                    this.richTextBox1.SelectionColor = Color.Red;
                    this.richTextBox1.SelectionStart = richTextBox1.Text.Length;
                    //this.richTextBox1.SelectedText = msg + Environment.NewLine;
                    this.richTextBox1.SelectedText = msg;
                }
                else
                {
                    this.richTextBox1.SelectionColor = Color.Black;
                    this.richTextBox1.SelectionStart = richTextBox1.Text.Length;
                    this.richTextBox1.SelectedText = msg;
                }
                this.richTextBox1.ScrollToCaret();
            }
        }
        #endregion
        #region UpdateTestDataFunctions
        private void updateCountNum()
        {
            stpInfo.RJ45Num++;
            stpInfo.PowerConnectNum++;
            listView1.Items[5].SubItems.RemoveAt(1);
            listView1.Items[5].SubItems.Add(stpInfo.RJ45Num.ToString());
            listView1.Items[6].SubItems.RemoveAt(1);
            listView1.Items[6].SubItems.Add(stpInfo.PowerConnectNum.ToString());

            
        }
        private void updateContinueFail(bool bAdded)
        {
            if (bAdded)
                stpInfo.ContinueFailNum++;
            else
                stpInfo.ContinueFailNum = 0;
            listView1.Items[7].SubItems.RemoveAt(1);
            listView1.Items[7].SubItems.Add(stpInfo.ContinueFailNum.ToString());
           
        }

        private void UpdatePassFailNum()
        {

            this.lb_TotalPASS.Text = Convert.ToString(curTestInfo.passNum);
            this.lb_TotalFAIL.Text = Convert.ToString(curTestInfo.failNum);
            if (Convert.ToDecimal(curTestInfo.failNum) == 0)
            {
                this.lb_Retest.Text = "0.00%";
            }
            else
            {
                Decimal nRetestRate = Convert.ToDecimal(curTestInfo.failNum) / Convert.ToDecimal(curTestInfo.failNum + curTestInfo.passNum) * 100;
                if (nRetestRate > 5)
                {
                    this.lb_Retest.ForeColor = Color.Red;

                }
                else
                    this.lb_Retest.ForeColor = Color.Black;
                this.lb_Retest.Text = Convert.ToString(nRetestRate);
                if (lb_Retest.Text.Length > 7)
                    this.lb_Retest.Text = lb_Retest.Text.Substring(0, 5) + "%";
                else
                    this.lb_Retest.Text += "%";
            }
            if (curTestInfo.bLoopTest)
            {
                Decimal nRetestRate = Convert.ToDecimal(this.loop_Fail.Text) / (Convert.ToDecimal(this.loop_Pass.Text) + Convert.ToDecimal(this.loop_Fail.Text)) * 100;
                if (nRetestRate > 5)
                {
                    this.loop_Retest.ForeColor = Color.Red;

                }
                else
                    this.loop_Retest.ForeColor = Color.Black;
                this.loop_Retest.Text = Convert.ToString(nRetestRate);
                if (loop_Retest.Text.Length > 7)
                    this.loop_Retest.Text = lb_Retest.Text.Substring(0, 5) + "%";
                else
                    this.loop_Retest.Text += "%";
            }

        }
        private int string2Int(string str)
        {
            try
            {
                return Convert.ToInt32(str);
            }

            catch (Exception ex)
            {
                return -1;
            }
        }
        #endregion
        #region TestRecordFunctions
        /* private bool LogSave(bool bResult)
         {
             string destTxt = "";
             string result = "FAIL";
             if (!bResult && endInfo.ErrorCode.Length < 6)
             {
                 endInfo.ErrorCode = endInfo.ErrorCode.PadRight('F');
             }
             //Save Local log
             string StrLogTmp;
             bool bFtpPath = false;
             bool bDateTemp = false;
             bool bftp = false;
             result = bResult.ToString();
             string strFtpPath = null;
             string strTime_Now = System.DateTime.Now.ToString("yyyy-MM-dd");
             if (bResult)
             {
                 StrLogTmp = string.Format("{0}\\{1}\\{2}\\{3}\\PASS_{4}_{5}_{6}.rtf",
                             stpInfo.model,
                             stpInfo.station,
                             DateTime.Now.ToString("yyyyMMdd"),
                             stpInfo.stationNO,
                             curTestInfo.scanPSN,
                             this.rb_SfisON.Checked ? "SfcOn" : "SfcOff",
                             DateTime.Now.ToString("HHmmss")
                 );
             }
             else
             {
                 StrLogTmp = string.Format("{0}\\{1}\\{2}\\{3}\\FAIL_{4}_{5}_{6}_{7}.rtf",
                             stpInfo.model,
                             stpInfo.station,
                             DateTime.Now.ToString("yyyyMMdd"),
                             stpInfo.stationNO,
                              curTestInfo.scanPSN,
                             this.rb_SfisON.Checked ? "SfcOn" : "SfcOff",
                             DateTime.Now.ToString("HHmmss"), endInfo.ErrorCode.Substring(0, 6)
                 );

             }
             //-------Save local log--------------------------
             string state = this.rb_SfisON.Checked ? "SfcOn" : "SfcOff";
             destTxt = string.Format("{0}\\{1}", stpInfo.serverLog, StrLogTmp);
             try
             {

                 string buff = Path.GetDirectoryName(destTxt);
                 if (!Directory.Exists(buff))
                 {
                     Directory.CreateDirectory(buff);
                 }
                 this.richTextBox1.SaveFile(destTxt);
             }
             catch (System.Exception ex)
             {
                 SetText(ex.ToString());
                 endInfo.ErrorCode = "SVLOG0 Save Local Log error";
                 SetText(endInfo.ErrorCode);
                 return false;
             }

             if (bResult)
             {

                 result = "PASS";
             }
             else
             {
                 result = "FAIL";
             }
             //-------Save server log--------------------------
             string TestLogpath = @"C:\LitePoint\IQfact_plus\IQfact+_QCA_639x_4.0.0.5_Lock\bin\Log\";
             string Testlog = stpInfo.localLog + "\\" + stpInfo.model + "\\" + stpInfo.station + "\\" + strTime_Now + "\\" + result + "_" + curTestInfo.scanPSN + "_" + state + "_" + DateTime.Now.ToString("HHmmss") + "\\";
             if (!Directory.Exists(Testlog))
             {
                 Directory.CreateDirectory(Testlog);

             }
             strFtpPath = stpInfo.serverLog + "\\" + stpInfo.model + "\\" + stpInfo.station + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\" + stpInfo.stationNO + "\\";
             if (File.Exists(destTxt))
             {
                 string[] fileListPass = Directory.GetFiles(strFtpPath, "*.rtf");
                 if (fileListPass.Length != 0)
                 {
                     foreach (string file in fileListPass)
                     {
                         if (this.rb_SfisON.Checked)
                         {

                             bDateTemp = ftp.DirectoryExist(stpInfo.model, stpInfo.stationNO, strTime_Now, curTestInfo.scanPSN + "_" + result);
                             while (bDateTemp == false)
                             {
                                 bFtpPath = Ftp.CreateDir(stpInfo.model, stpInfo.stationNO, strTime_Now, curTestInfo.scanPSN + "_" + result);
                                 bDateTemp = Ftp.DirectoryExist(stpInfo.model, stpInfo.stationNO, strTime_Now, curTestInfo.scanPSN + "_" + result);
                             }
                             FileInfo fi = new FileInfo(file);
                             strFtpPath = stpInfo.model + "/" + stpInfo.stationNO + "/" + strTime_Now + "/" + curTestInfo.scanPSN + "_" + result;
                             bftp = Ftp.UploadFile(strFtpPath, file);

                             File.Copy(file, Testlog + "\\" + result + "_" + state + "_" + curTestInfo.scanPSN + "_" + DateTime.Now.ToString("HHmmss") + ".rtf", true);
                             while (bftp == false)
                             {
                                 MessageBox.Show("Save the log to server failed,Please check the connnection to the server!");
                             }
                             File.Delete(file);
                         }
                         else
                         {

                             File.Copy(file, Testlog + "\\" + result + "_" + state + "_" + curTestInfo.scanPSN + "_" + DateTime.Now.ToString("HHmmss") + ".rtf", true);
                             File.Delete(file);
                         }
                     }
                 }
                 //---------------Copy Tool 生成的log--------------
                 //string server_path = result + "_" + curTestInfo.scanPSN + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");

                 string[] strList = System.IO.Directory.GetFileSystemEntries(TestLogpath);
                 foreach (string file1 in strList)
                 {
                     if (this.rb_SfisON.Checked)
                     {
                         if (System.IO.File.Exists(file1))
                         {
                             bDateTemp = Ftp.DirectoryExist(stpInfo.model, stpInfo.stationNO, strTime_Now, curTestInfo.scanPSN + "_" + result);
                             while (bDateTemp == false)
                             {
                                 bFtpPath = Ftp.CreateDir(stpInfo.model, stpInfo.stationNO, strTime_Now, curTestInfo.scanPSN + "_" + result);
                                 bDateTemp = Ftp.DirectoryExist(stpInfo.model, stpInfo.stationNO, strTime_Now, curTestInfo.scanPSN + "_" + result);
                             }
                             strFtpPath = stpInfo.model + "/" + stpInfo.stationNO + "/" + strTime_Now + "/" + curTestInfo.scanPSN + "_" + result;
                             bftp = Ftp.UploadFile(strFtpPath, file1);
                             File.Copy(file1, Testlog + System.IO.Path.GetFileName(file1), true);
                             File.Delete(file1);
                         }
                     }
                     else
                     {

                         if (System.IO.File.Exists(file1))
                         {

                             //CopyFile(file1, Testlog + System.IO.Path.GetFileName(file1), true);
                             File.Copy(file1, Testlog + System.IO.Path.GetFileName(file1), true);
                             File.Delete(file1);
                         }

                     }
                 }


             }

             //}

             return true;
         }
         * */
        #endregion
        #region TimerFunctions
        private void timer_CheckFinish_Tick(object sender, EventArgs e)
        {
            if (endInfo.Finished)
            {
                timer_CheckFinish.Enabled = false;
                if (endInfo.Result)
                {
                    // LogSave(endInfo.Result);
                    this.SetStatusFlag(STATUSFLAG.PASS);
                    return;
                }
                else
                {
                    //LogSave(endInfo.Result);
                    this.SetStatusFlag(STATUSFLAG.FAIL, endInfo.ErrorCode);
                    return;
                }
            }
        }
        private void timer_Count_Tick(object sender, EventArgs e)
        {
            curTestInfo.cycleTime++;
            this.lb_TestTime.Text = curTestInfo.cycleTime.ToString() + "s";
        }
        private void timer_checkSFC_Tick(object sender, EventArgs e)
        {

        }
        #endregion
        #region RS232_Functions
        private void InitialSFISCom()
        {
            if (stpInfo.SfisCom.Length != 0)
            {
                string sf = stpInfo.SfisCom;
                com_SFIS.PortName = sf;
                com_SFIS.Close();
                com_SFIS.BaudRate = 9600;
                try
                {
                    com_SFIS.Open();
                }
                catch (Exception)
                {

                    Console.WriteLine("");
                }
                
            }
        }
        private void InitialCOM_LED()
        {
            if (stpInfo.ComLed.Length != 0)
            {
                string sf = stpInfo.ComLed;
                COM_LED.PortName = sf;
                COM_LED.Close();
                COM_LED.BaudRate = 9600;
                COM_LED.Open();
            }
        }

        private void serialPort_Fixture_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            string buff = serialPort_Fixture.ReadExisting();
            curTestInfo.fixRecv += buff;
            SetText(buff);
        }

    
        //private void serialPort_DUT_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        //{
        //    string buff = serialPort_DUT.ReadExisting();
        //    curTestInfo.comDutRecv += buff;
        //    SetText(buff);
        //}
        private void serialPortCOM3_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            bool bStatus = false;
            Thread.Sleep(300);
            string buff;
            Byte[] receivedData = new Byte[serialPortCOM3.BytesToRead];//创建接收字节数组
            serialPortCOM3.Read(receivedData, 0, receivedData.Length); //读取数据,读取到receivedData中的是字符的ASCII码
            serialPortCOM3.DiscardInBuffer();                          //清空SerialPort控件的Buffer
            Thread.Sleep(1500);
            string strRcv10 = null;
            //int decNum = 0;//存储十进制
            string strRcv16 = null;
            for (int i = 0; i < receivedData.Length; i++)
            {
                strRcv10 += ((char)Convert.ToInt32(receivedData[i]));//把字节转换成整型，再强转成char
            }
            //以16进制显示
            for (int i = 0; i < receivedData.Length; i++)
            {
                strRcv16 += receivedData[i].ToString("X2");  //16进制显示
            }

            curTestInfo.comDutRecv16 += strRcv16;

            buff = strRcv10;
            //string buff = serialPort_DUT.ReadExisting();
            curTestInfo.comDutRecv += buff;
            SetTestMessage(buff);
            Rs232re = curTestInfo.comDutRecv;
            if (curTestInfo.comDutRecv.Contains("rs232"))
            {
                bStatus = true;
                SetTestMessage("rs232 Test PASS\r\n");
            }
            else
            {
                bStatus = false;
                SetTestMessage("rs232 Test Fail\r\n");
                endInfo.ErrorCode = "rs2320";
            }

        }

        private void serialPort_DUT_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            bool bStatus = false;
            Thread.Sleep(300);
            string buff;
            Byte[] receivedData = new Byte[serialPort_DUT.BytesToRead];//创建接收字节数组
            serialPort_DUT.Read(receivedData, 0, receivedData.Length); //读取数据,读取到receivedData中的是字符的ASCII码
            serialPort_DUT.DiscardInBuffer();                          //清空SerialPort控件的Buffer
            Thread.Sleep(1500);
            string strRcv10 = null;
            //int decNum = 0;//存储十进制
            string strRcv16 = null;
            for (int i = 0; i < receivedData.Length; i++)
            {
                strRcv10 += ((char)Convert.ToInt32(receivedData[i]));//把字节转换成整型，再强转成char
            }
            //以16进制显示
            for (int i = 0; i < receivedData.Length; i++)
            {
                strRcv16 += receivedData[i].ToString("X2");  //16进制显示
            }

            curTestInfo.comDutRecv16 += strRcv16;

            buff = strRcv10;
            //string buff = serialPort_DUT.ReadExisting();
            curTestInfo.comDutRecv += buff;
            //SetTestMessage(buff);
            Rs485re = curTestInfo.comDutRecv;
        }

        private void com_SFIS_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            bool sa = rb_SfisOff.Checked;
            bool ss = rb_SfisON.Checked;
            if (rb_SfisOff.Checked)
                return;
            //if (curTestInfo.onTest)
            //    return;
            string RevcData = this.com_SFIS.ReadLine();
            RevcData = RevcData.Trim();
            this.curTestInfo.m_sSfcRecv = RevcData;
        }

        private bool serialPort_SFIS_SendAndWaitResult(string cmd, int timeout, string exp)
        {
            string command = cmd;
            curTestInfo.m_sSfcRecv = "";
            try
            {
                com_SFIS.Write(command);
                //      int nTimeout = timeout * 10;
                int nTimeout = timeout;
                while (nTimeout > 0)
                {
                    if (curTestInfo.m_sSfcRecv.Contains(exp)) break;
                    else
                        Thread.Sleep(100);
                    nTimeout--;
                }
                if (nTimeout <= 0)
                {
                    return false;
                }
                else
                    return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SFIS COM異常：" + ex.Message);
                return false;
            }
        }
        // COM_LED
        private void COM_LED_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            bool sa = rb_SfisOff.Checked;
            bool ss = rb_SfisON.Checked;
            string RevcData = this.COM_LED.ReadLine();
            RevcData = RevcData.Trim();
            this.curTestInfo.m_COM_LEDRecv = RevcData;
        }

        #endregion
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void toolStripStatusLabel5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label_StationNO_Click(object sender, EventArgs e)
        {

        }

        private void label_Result_Click(object sender, EventArgs e)
        {

        }

        private void rb_SfisOff_CheckedChanged(object sender, EventArgs e)
        {
            this.BackColor = Color.Yellow;
        }

        private void rb_SfisON_CheckedChanged(object sender, EventArgs e)
        {
            this.BackColor = Color.LightSkyBlue;
        }

        /// <summary>
        /// 獲取攝像頭驅動Comport
        /// </summary>
        private void getCamList()
        {
            videoSourcePlayer = new CameraDevices();
            try
            {
                videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                cbbCam1.Items.Clear();
                if (videoDevices.Count == 0)
                    throw new ApplicationException();
                //DeviceExist = true;
                foreach (FilterInfo device in videoDevices)
                {
                    cbbCam1.Items.Add(device.Name);
                }
                cbbCam1.SelectedIndex = 0;
            }
            catch (ApplicationException)
            {
                cbbCam1.Items.Add("未找到可用設備");
            }
        }
        /// <summary>
        /// 連接攝像頭
        /// </summary>
        private void CameraConn(int videoname)
        {
            VideoCaptureDevice videoSource = new VideoCaptureDevice();
            //for (int i = 0; i < cbbCam1.Items.Count; i++)
            //{
            //    videoSource = new VideoCaptureDevice(videoDevices[i].MonikerString);
            //    if (videoSource.IsRunning)
            //    {
            //        videoSource.Stop();
            //    }
            //}
            videoSource = new VideoCaptureDevice(videoDevices[videoname].MonikerString);
            //videoSource = new VideoCaptureDevice(videoDevices[cbbCam1.SelectedIndex].MonikerString);
            videoSource.VideoResolution = videoSource.VideoCapabilities[1];
            videoSource.DesiredFrameSize = new System.Drawing.Size(640, 480);
            videoSource.DesiredFrameRate = 1;

            videoSourcePlayer1.VideoSource = videoSource;

            //videoSource.NewFrame+=
            videoSourcePlayer1.Start();


        }

        private void videoSourcePlayer1_MouseClick(object sender, MouseEventArgs e)
        {
            Bitmap bit = new Bitmap(videoSourcePlayer1.GetCurrentVideoFrame());
            double size_y = e.Y * ((double)videoSourcePlayer1.GetCurrentVideoFrame().Height / (double)videoSourcePlayer1.GetCurrentVideoFrame().Height);
            double size_x = e.X * ((double)videoSourcePlayer1.GetCurrentVideoFrame().Width / (double)videoSourcePlayer1.GetCurrentVideoFrame().Width);
            Color color = bit.GetPixel((int)size_x, (int)size_y);
            size_text.Text = "X:" + size_x.ToString() + "    " + "Y:" + size_y.ToString();
            bit.Dispose();
        }

        private void size_text_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbEnableLoop_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label_Model_Click(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void label_Error_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void TE_MFG_FormClosed(object sender, FormClosedEventArgs e)
        {
            new CmdMessage("cmd.exe", false).SendCmd($"start taskkill /F /IM \"{stpInfo.FtuKill}.exe\"");
        }
    }
    public class MessageEventArgs : System.EventArgs
    {
        public byte category;
        public string msgContent;
    }
}
