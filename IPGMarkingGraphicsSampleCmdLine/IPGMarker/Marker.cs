using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using IpgMarkingGraphicsLibrary;


// Test Program:  
//      -Make sure IPGMarkingGraphicsLibrary.msi is installed and Referenced
//      -Rename to actual scanner name, compile, and execute


namespace IPGMarker
{
    class Marker
    {
        public float pitch = 0.050f;    // Close to spot size

        static void Main(string[] args)
        {
            try
            {

                List<ScannerInfo> scanners = Scanner.Scanners();

                string name = "Laser.local.";  // rename to actual scanner name
                //string IPGGraphicsDir = "C:\vs";

                Scanner head = new Scanner(name, true, Units.Millimeters);
                Console.WriteLine("Connected to To:" + name);

                // Hardware Signals
                ErrorBits Err = head.Error;
                InputSignalBits Inputs = head.InputSignals;
                OutputSignalBits Outputs = head.OutputSignals;
                UInt32 PortA = head.PortA.Value;
                UInt32 PortB = head.PortB.Value;
                UInt32 PortC = head.PortC.Value;

                string IPGGraphicsDir = Environment.GetEnvironmentVariable("IPG_ROOT");

                float pitch  = 0.050f;    // Close to spot size
                float energy = 0.25e-3f;  // Joules 

                // Text
                VectorList textVectors = new VectorList(new TextProperties( "IPG Photonics Graphics Library Test" + DateTime.Now.ToString(), HersheyFont.Sans, 20, 0));
                textVectors.WrapCircle(0, true);
               
                // DXF
                string dxfName = IPGGraphicsDir + @"\vs\dxf\circle.dxf";
                VectorList dxfVectors = new VectorList(new DxfProperties(dxfName,true));
                dxfVectors.Scale(0.1f, 0.1f, 0.1f);
                dxfVectors.Shift(20, -30f);
                dxfVectors.Append(new VectorList(new FillProperties(dxfVectors, (float)(45.0f * Math.PI / 180.0f), pitch, pitch / 2,  FillDirection.UniDirection, FillType.EdgeToEdge)));

                // HPGL
                //string hpglName = IPGGraphicsDir + @"\sailboat.plt";
                //VectorList hpglVectors = new VectorList(new HpglProperties(hpglName, true));
                //hpglVectors.Scale(0.004f, 0.004f, 0.004f);
                //hpglVectors.Shift(35f, 0);
                //hpglVectors.Append(new VectorList(new FillProperties(hpglVectors, (float)(-45.0f * Math.PI / 180.0f), pitch, pitch / 2, FillDirection.UniDirection, FillType.EdgeToEdge)));

                // Image
                //string imageName = IPGGraphicsDir + @"\Mona_Lisa.jpg";
                //PointList imagePoints = new PointList(new ImageProperties(imageName, 25f,pitch,false));

                // Barcode
                VectorList barcodeVectors = new VectorList(new BarcodeProperties(BarcodeType.QRCode, 20.0f, "IPG Photonics"));
                VectorList outline = new VectorList(new BoxProperties(25.0f));  // used to invert for negative
                barcodeVectors.Append(outline);
                barcodeVectors.Shift(-35, -25);

                // Fill Barcode
                VectorList fillVectors = new VectorList(new FillProperties(barcodeVectors, (float)(90.0f * Math.PI / 180.0f), pitch, pitch / 2,  FillDirection.UniDirection, FillType.EdgeToEdge));
                barcodeVectors = fillVectors;

                // Polygon
                VectorList polygonVectors = new VectorList(new PolygonProperties(8,10));
                polygonVectors.Append(new VectorList(new PolygonProperties(3, 5)));
                polygonVectors.Append(new VectorList(new FillProperties(polygonVectors, (float)(00.0f * Math.PI / 180.0f), pitch, pitch / 2,  FillDirection.UniDirection, FillType.EdgeToEdge)));
                polygonVectors.Shift(-30, 5);

                // Spiral
                VectorList spiralVectors = new VectorList(new SpiralProperties(5,10,1));
                spiralVectors.Shift( 0, 30);

                // Laser Parameters
                OutputVectorsProperties VectorProperties = new OutputVectorsProperties(pitch, energy, Optimization.Default);
                OutputPointsProperties PointProperties = new OutputPointsProperties(energy, Optimization.Default);

                // Output to head
                head.Laser(LaserAction.Enable);
                head.Output(textVectors, VectorProperties);
                //head.Output(dxfVectors, VectorProperties);
                //head.Output(imagePoints, PointProperties);
                //head.Output(barcodeVectors, VectorProperties);
                //head.Output(hpglVectors, VectorProperties);
                //head.Output(polygonVectors, VectorProperties);
                //head.Output(spiralVectors, VectorProperties);
                head.Laser(LaserAction.Disable);

                head.Close();

              
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);       // Basic Error
                //Console.WriteLine(ex.ToString());  // More details
                Console.WriteLine("Press any key to exit.");
                Console.ReadKey();
            }


        }
    }
}
