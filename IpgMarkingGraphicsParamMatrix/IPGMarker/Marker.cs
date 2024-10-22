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


namespace ParameterMatrix
{
    class Marker
    {
        static void Main(string[] args)
        {
            try
            {

                string name = "laserAdam2.local.";  // rename to actual scanner name
               
                Scanner head = new Scanner(name, true, Units.Millimeters);
                Console.WriteLine("Connected to To:" + name);

                // default text 
                float text_pitch  = 0.025f;    // Close to spot size
                float text_energy = 0.50e-3f;  // Joules 

                // scale factor for grid steps
                int steps_per_decade = 6;
                float scale_factor = (float) Math.Pow(10,(Math.Log10(10)/steps_per_decade));

                // Starting Values
                float start_hatch  = (float) (0.001 * Math.Pow (scale_factor,3));    // 3.3um
                float start_energy = 1.0e-3f;
                float start_pitch  = 0.025f;
                Optimization Opt = Optimization.Default;

                float box_size = 7.0f;  // size of box
                float box_gap  = 1.0f; // between boxes

                // Number of boxes in grid
                int rows = 10;
                int cols = 10;

                // Output stuff
                head.Laser(LaserAction.Enable);

                VectorList textVectors = new VectorList(new TextProperties("Hatch vs Energy: Pitch = " + Math.Round(start_pitch * 1000, 1).ToString() + "um ", HersheyFont.Sans, box_size / 2, 0));
                textVectors.Shift(0, ( (rows+2) * box_size + (rows+1) * box_gap) / 2.0f,0); 
                head.Output(textVectors, new OutputVectorsProperties(text_pitch, text_energy, Optimization.Default));

                float energy = start_energy;
                float ypos = -((rows+1) * box_size + rows * box_gap) / 2.0f; // set to start at bottom
                for (int j = 0; j <= rows; j++)  // Y
                {
                    float hatch = start_hatch;
                    float pitch = start_pitch;
                    float xpos = -((cols+1) * box_size + cols*box_gap) / 2.0f; // set to start at left
                    for (int i = 0; i <= cols; i++) // x
                    {
                        if (j == 0) // bottom row text
                        {
                            if (i > 0)
                            {
                                VectorList text = new VectorList(new TextProperties((Math.Round(hatch * 1000, 1)).ToString() + "um", HersheyFont.Sans, box_size / 4, 0));
                                text.Shift(xpos, ypos);
                                head.Output(text, new OutputVectorsProperties(text_pitch, text_energy, Optimization.Default));
                            }
                        }
                        else
                        if (i == 0)  // left collumn text
                        {
                            VectorList text = new VectorList(new TextProperties((Math.Round(energy * 1000, 2)).ToString() + "mJ", HersheyFont.Sans, box_size / 4, 0));
                            text.Shift(xpos, ypos);
                            head.Output(text, new OutputVectorsProperties(text_pitch, text_energy, Optimization.Default));
                        }
                        else  // actual filled box
                        {
                            VectorList box = new VectorList(new BoxProperties(box_size));  // used to invert for negative
                            box = new VectorList(new FillProperties(box,0,hatch,0, FillDirection.UniDirection, FillType.EdgeToEdge));
                            box.Shift(xpos, ypos);
                            head.Output(box, new OutputVectorsProperties(pitch, energy, Opt));
                        }
                        if (i > 0)// these are output columns
                        { 
                            hatch = hatch * scale_factor; // increase spacing between lines
                            //pitch = pitch * scale_factor; // increase spacing between pulses
                        }
                        xpos += (box_gap + box_size);
                    }
                    ypos += (box_gap + box_size);
                    if (j > 0) // this are real columns
                    {
                        energy = energy / scale_factor;  // decrease energy
                    }
                }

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
