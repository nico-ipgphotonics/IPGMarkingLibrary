using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IpgMarkingGraphicsLibrary;

namespace ExampleApplication
{
	class Program
	{
		static void Main(string[] args) {
			try
			{
				Scanner scanner = new Scanner("Laser.local.", true, Units.Millimeters);
				
				FillProperties fill_properties; VectorList ipg_logo; VectorList barcode;
				VectorList fill;
				OutputVectorsProperties output_properties;
				DxfProperties DxfProperties = new DxfProperties("ipg_logo.dxf", true);
				float rotation = (float)(90 * Math.PI / 180); // 90 degrees converted to radians
				float spacing = 0.05f; 
				float joules = 0.0005f;
				output_properties = new OutputVectorsProperties(spacing, joules, Optimization.Quality); ipg_logo = new VectorList(DxfProperties);
				fill_properties = new FillProperties(ipg_logo, rotation, spacing, 0, FillDirection.UniDirection, FillType.Orthogonal);
				
				for (int serial_number = 0; serial_number < 100; serial_number++)
				{
					barcode = new VectorList(new BarcodeProperties(BarcodeType.QRCode, 10F, serial_number.ToString()));
					fill = new VectorList(fill_properties); barcode.Append(fill); barcode.Rotate(0, 0, rotation); scanner.Wait(WaitEvent.StartBit); scanner.Laser(LaserAction.Enable);
					scanner.Output(ipg_logo, output_properties); scanner.Output(barcode, output_properties); scanner.Laser(LaserAction.Disable);
				}
				scanner.Close();
			}
			catch (LibraryException ex)
			{
				string exception_message = ex.Message;
			}
		}
	}
}
