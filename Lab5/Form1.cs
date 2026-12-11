using System.Xml;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name: Adam Adegoke
         * Date: December 10 2026
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: 
         * */

        //class-level random object
        Random rand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            radOneRoll.Checked = true;


            //add your name to end of form title
            this.Text += " Adam Adegoke";

        } // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            //call the function
            ClearOneRoll();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //call the function
            ClearStats();

        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int dice1, dice2;
            //call ftn RollDice, placing returned number into integers
            dice1 = RollDice();
            dice2 = RollDice();
            //place integers into labels
            lblDice1.Text = dice1.ToString();
            lblDice2.Text = dice2.ToString();
            // call ftn GetName sending total and returning name
            int diceTotal = dice1 + dice2;
            string name = GetName(diceTotal);
            //display name in label
            lblRollName.Text = name;
        }

        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void ClearOneRoll()
        {
            //clear labels
            lblDice1.Text = "";
            lblDice2.Text = "";
        }


        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */
        private void ClearStats()
        {
            //reset nud to minimum value
            nudNumber.Value = nudNumber.Minimum;
            //unselect chkbox
            chkSeed.Checked = false;
            //clear labels and listbox
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";
            lstMarks.Items.Clear();
        }


        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private int RollDice()
        {
            //return random number between 1 and 6
            return rand.Next(1, 7);
        }


        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/
        private string GetName(int total)
        {
            string output;

            switch (total)
            {
                case 2:
                    output = "Snake Eyes";
                    break;
                case 3:
                    output = "Little Joe";
                    break;
                case 5:
                    output = "Fever";
                    break;
                case 7:
                    output = "Most Common";
                    break;
                case 9:
                    output = "Center FIeld";
                    break;
                case 11:
                    output = "Yo-leven";
                    break;
                case 12:
                    output = "Boxcars";
                    break;
                default:
                    output = "No special name";
                    break;
            }

            return output;
        }


        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            //call ftn DataPresent twice sending string returning boolean

            //if data present in both labels, call SwapData sending both strings

            //put data back into labels

            //if data not present in either label display error msg
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/


        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array

            //check if seed value

            //fill array using random number

            //call CalcStats sending and returning data

            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 

        } // end Generate click

        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            //hide group box mark stats and show the other
            grpMarkStats.Hide();
            grpOneRoll.Show();
        }

        private void radRollStats_CheckedChanged(object sender, EventArgs e)
        {
            //hide group box one stats and show the other
            grpOneRoll.Hide();
            grpMarkStats.Show();
        }

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
    }
}
