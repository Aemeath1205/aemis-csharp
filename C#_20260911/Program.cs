using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__20260911
{
    
    //接口，工作性质
    interface IActions
    {
        void WorkAction();
    }
    //抽象类，雇员
    abstract class Employee
    {
        private string name;       //雇员姓名
        private string sex;        //雇员性别
        private string entrytime;  //雇员入职时间
        public string Name         //姓名属性
        {
            get { return name; }
            set { name = value; }
        }

        public string Sex          //性别属性
        {
            get { return sex; }
            set { sex = value; }
        }
        public string Entrytime    //入职时间属性
        {
            get { return entrytime; }
            set { entrytime = value; }
        }
        //抽象方法，休假
        public abstract void HaveHoliday(string name, string year);
        //抽象方法，加班
        public abstract void WorkOvertime();

    }
    //经理类，继承雇员类和接口
    class Manager : Employee, IActions
    {
        public delegate void EmpDelegate();             //委托声明
        public event EmpDelegate EmpEvent1, EmpEvent2;   //事件声明
        private int worktime;                           //工作时间
        public int Worktime                             //工作时间属性
        {
            get { return worktime; }
            set { worktime = value; }
        }
        //方法，信息显示
        public void ShowInfo()
        {
            Console.WriteLine("姓名：" + base.Name);
            Console.WriteLine("性别：" + base.Sex);
            Console.WriteLine("职位：" + "经理");
            Console.WriteLine("入职时间：" + base.Entrytime);
            Console.WriteLine("工作时间：" + worktime + "个月");
        }
        //休假方法重写 
        public override void HaveHoliday(string name, string year)
        {
            //当前时间
            DateTime nowtime = DateTime.Now;
            int nowyear = int.Parse(nowtime.Year.ToString());
            int nowmonth = int.Parse(nowtime.Month.ToString());
            //入职时间
            int yy = int.Parse(year.Substring(0, 4).ToString());
            int mm = int.Parse(year.Substring(year.IndexOf('.') + 1).ToString());
            //入职总月数
            int totalMonth = (nowyear - yy) * 12 + (nowmonth - mm);
            if (totalMonth > 36 && worktime >= 12)
                Console.WriteLine("{0}经理可带薪休假30天", name);
            else
                Console.WriteLine("很遗憾，{0}经理，你不满足带薪休假条件", name);

        }
        //方法重写，触发加班事件
        public override void WorkOvertime()
        {
            Console.WriteLine("{0}：有紧急任务，需要大家加班！", base.Name);
            EmpEvent1();
        }
        //实现工作性质接口
        public void WorkAction()
        {
            Console.WriteLine("经理从事管理工作");
        }
        //方法，触发发工作事件
        public void PayOff()
        {
            Console.WriteLine("{0}：发薪时间到！", base.Name);
            EmpEvent2();
        }
    }
    //员工类，继承雇员类和接口
    class Worker : Employee, IActions
    {
        protected int worktime;         //工作时间
        public Worker(int worktime)      //构造函数，输入工作时间
        {
            this.worktime = worktime;
        }
        //方法，信息显示
        public void ShowInfo()
        {
            Console.WriteLine("姓名：" + base.Name);
            Console.WriteLine("性别：" + base.Sex);
            Console.WriteLine("职位：" + "职员");
            Console.WriteLine("入职时间：" + base.Entrytime);
            Console.WriteLine("工作时间：" + worktime + "个月");
        }
        //方法，休假
        public override void HaveHoliday(string name, string year)
        {
            //当前时间
            DateTime nowtime = DateTime.Now;
            int nowyear = int.Parse(nowtime.Year.ToString());
            int nowmonth = int.Parse(nowtime.Month.ToString());
            //入职时间
            int yy = int.Parse(year.Substring(0, 4).ToString());
            int mm = int.Parse(year.Substring(year.IndexOf('.') + 1).ToString());
            //入职总月数
            int totalMonth = (nowyear - yy) * 12 + (nowmonth - mm);
            if (totalMonth > 12 && worktime >= 15)
                Console.WriteLine("{0}可带薪休假15天", name);
            else
                Console.WriteLine("很遗憾，{0}入职"+totalMonth+"个月,工作"+worktime+"个月，你不满足带薪休假条件", name);
        }
        //方法，加班
        public override void WorkOvertime()
        {
            Console.WriteLine("{0}：紧急任务来了，唉，又要加班。", base.Name);
        }
        //实现工作性质接口
        public void WorkAction()
        {
            Console.WriteLine("员工从事研发工作");
        }
        //方法，领工资
        public void ReceiveSalary()
        {
            Console.WriteLine("{0}：终于发工资了！", base.Name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "公司日常管理";
            Console.WriteLine("--------------------------------------");
            //经理信息
            Manager mg = new Manager();
            mg.Name = "孟浩亮";
            mg.Sex = "男";
            mg.Entrytime = "2000.8";
            mg.Worktime = 15;
            mg.ShowInfo();
            mg.WorkAction();
            mg.HaveHoliday(mg.Name, mg.Entrytime);
            Console.WriteLine("--------------------------------------");
            //员工信息
            Worker wk = new Worker(12);
            wk.Name = "张丽";
            wk.Sex = "女";
            wk.Entrytime = "2020.12";
            wk.ShowInfo();
            wk.WorkAction();
            wk.HaveHoliday(wk.Name, wk.Entrytime);
            Console.WriteLine("--------------------------------------");
            //加班
            mg.EmpEvent1 += wk.WorkOvertime;
            mg.WorkOvertime();
            Console.WriteLine("--------------------------------------");
            //发工资
            mg.EmpEvent2 += wk.ReceiveSalary;
            mg.PayOff();
            Console.WriteLine("--------------------------------------");
            Console.ReadLine();
        }
    }


}

