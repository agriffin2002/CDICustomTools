using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;


namespace CDI_Custom_Tools
{
    public class WinFormsFunctions
    {
        /// <summary>
        /// This function recursively loop through all of the containers in the container given and clear the textboxes within each container.
        /// </summary>
        /// <param name="container">Container to clear textboxes in.</param>
        public static void ClearTextboxes(Control container)
        {
            foreach (Control ctl in container.Controls)
            {
                var textBox = ctl as TextBox;
                if (textBox != null)
                {
                    textBox.Text = String.Empty;
                }
                if (ctl.Controls.Count > 0)
                {
                    ClearTextboxes(ctl);
                }
            }
        } 
        //public static void ClearTextboxes(Control container)
        //{
        //    foreach (Control ctl in container.Controls)
        //    {
        //        try
        //        {
        //            TextBox textBox = ctl as TextBox;
        //            if (textBox != null)
        //            {
        //                textBox.Text = String.Empty;
        //            }
        //            if (ctl.Controls.Count > 0)
        //            {
        //                ClearTextboxes(ctl);
        //            }
        //        }
        //        catch (System.InvalidCastException oEX)
        //        {
        //        }
        //    }
        //}

        /// <summary>
        /// This function will recursively loop through all of the containers in the container given and set the enable property 
        /// for any object that has a matching tag.
        /// </summary>
        /// <param name="a_blnEnabled">True or False for whether the object should be enabled or not.</param>
        /// <param name="a_strTag">The tag for the objects that need to have their enabled property changed.</param>
        /// <param name="a_objContainer">Container to start processing in.</param>
        public static void ChangeEnableObjectState(bool a_blnEnabled, string a_strTag, Control a_objContainer)
        {
            foreach (Control ctl in a_objContainer.Controls)
            {
                if (ctl.Tag == a_strTag)
                    ctl.Enabled = a_blnEnabled;

                if (ctl.Controls.Count > 0)
                    ChangeEnableObjectState(a_blnEnabled, a_strTag, ctl);
            }
        }
    }
}
