using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ToolBox
{
    /*
     * ToolBox:
     * Toolbox is representing collection of controls 
     * ex:textbox ,buttons and labels....
     * Every control will have its own functionlaity ,
     * according to  our requirement we will use the controls.
     * whenever we want to use a control concern control we have place or 
     * drag and drop on design part of .aspx file.
     * when we drag and drop the concern control code will be 
     * generateing automatically  with in the .aspz code 
     * window body section.
     * Every control in asp.net is defined by microsoft as a predefined class
     * All the control relate d predefined classes defined by microsoft with in the
     * system.web.ui.webcontrols bcl
     * 
     * In every control concern control related required properies,
     * events ,method defined by microsoft.
     * for example:
     * Textbox is a class which is defiend by microsoft with in
     * System.web.ui.controls bcl
     * whenever a control is  representing with in the toolbox windows it
     * is representing as concern control predefined class.
     * 
     * Properties Window:
     * This window will represent selected item properties and events.
     * 
     * properties:
     * properties is a member of a class ,which is  defining the shape of the object.
     * In ASP.net with en every control predefined class microsoft has defeind
     * concern control related properties.
     * property of a control can change in two ways.
     * 1)changing the property in design time.
     * 2)changing the property in run time.
     * 
     * 1)changing the propery in design time
     * we can change the property of control in design time in 2 ways.
     * a)by using property windows
     * 2)by .aspx code windows
     * 
     * 2)changing the propery in runtime:
     * if we want to access a property in runtime we can access
     * with the help of .aspx.cs code window.
     * 
     * Event:
     * Events is a members of a class
     * event is a reaction for some action.
     * event will execute for some action, if users will do some 
     * action.
     * event will execute which is called as event firing or 
     * event calling or event executing.
     * within every control class mircosoft has defined collection
     * of events.
     * within Textbox class microsoft defiend textbox related events.
     * within  button class button events
     * like button click event
     * 
     * Event Usage:
     * select the control:
     * open properties windows.
     * list out the events.
     * select the concern event which we want to implement 
     * and double click then it will generate concern event 
     * with in .aspx.cs code window.
     * 
     * syntax of event handler:
     * protected void Button1_Click(object sender, Eventt Args e)
     * {
     * }
     * 
     */
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false;
            //TextBox2.Text = "India";
            //here textbox 2 is a object of text box class 
            //where as text is a property  of textbox 
            //India is a value
            
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
          //  TextBox2.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
            //if (TextBox2.Text.Length > 0)
            //{
                btnSubmit.Enabled = true;
            //}
        }
    }
}