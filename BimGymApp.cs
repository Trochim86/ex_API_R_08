using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ex_API_R_03
{
    class BimGymApp : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            String assembleName = Assembly.GetExecutingAssembly().Location;
            string path = System.IO.Path.GetDirectoryName(assembleName);
            //Create Tab
            String tabName = "New BymGym";
            //String tabNtabNameNewame = "New NextBymGym";
            application.CreateRibbonTab(tabName);
            //Add tooltips
            
            //Create Panel
            var demoPAnel = application.CreateRibbonPanel(tabName, "BymGym");
            
            //Buttons
            PushButtonData btnDate1 = new PushButtonData("Btn1", "Btn1", assembleName, "ex_API_R_03.Command");
            PushButtonData btnDate2 = new PushButtonData("Btn2", "Btn2", assembleName, "ex_API_R_03.Command");
            PushButtonData btnDate3 = new PushButtonData("Btn3", "Btn3", assembleName, "ex_API_R_03.Command");

            btnDate1.ToolTip = "Empty Conteiter";
            btnDate1.ToolTipImage = new BitmapImage(new Uri(path + @"\EX_API_R_I1-01.png"));

            btnDate1.LargeImage = new BitmapImage(new Uri(path + @"\bunny.png"));
            btnDate2.LargeImage = new BitmapImage(new Uri(path + @"\pngwing.com.png"));
            btnDate3.Image =  new BitmapImage(new Uri(path + @"\bunny (1).png"));

            //Add button to panel
            demoPAnel.AddItem(btnDate1);
            demoPAnel.AddItem(btnDate2);

            demoPAnel.AddSeparator();
            demoPAnel.AddStackedItems(btnDate3, btnDate3);
            demoPAnel.AddSeparator();

            SplitButtonData sbdata = new SplitButtonData("Split Date Button", "New split");
            SplitButton sb = demoPAnel.AddItem(sbdata) as SplitButton;

            sb.AddPushButton(btnDate1);
            sb.AddPushButton(btnDate2);

            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)
        {
            return Result.Failed;
        }
    }
}
