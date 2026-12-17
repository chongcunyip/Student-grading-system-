
using ConsoleTables;
using System;
using System.Linq;
using System.Threading.Channels;


//Dictionary: 存储学生名字和分数(Key = 名字, Value = 分数)
Dictionary<string,int > StudentData = new Dictionary<string,int>(); 

//这些是主菜单循环，while (true)持续运行，直到选择退出case5
while (true)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Yellow; //颜色
    string Title = "Welcome to student grading system";
    Console.WriteLine($"\n{new string('=', 3)} {Title} {new string('=', 3)}");
    Console.ResetColor();

    var Menu = new ConsoleTable("Option", "Description");
    Menu.AddRow("1"," Add student");
    Menu.AddRow("2"," View summary");
    Menu.AddRow("3"," Edit student name");
    Menu.AddRow("4"," Edit student marks");
    Menu.AddRow("5"," Delete Student");
    Menu.AddRow("6"," Exit");

    Console.WriteLine(Menu.ToString());
    Console.Write("Choose your option:");
    string Choice = Console.ReadLine();

    switch (Choice) 
    {
        case "1":
            AddStudent(StudentData);
            break;
        
        case "2":
            PrintSummary(StudentData);
            break;
        
        case "3":
            EditStudentName(StudentData);
            break;
        
        case "4":
            EditStudentMarks(StudentData);
            break;

        case "5":
            DeleteStudent(StudentData);
            break;
        
        case "6":
            return;

        default:
            Console.WriteLine("Invalid Choice,please try again");
            break;
            
    }
    
}

//Add Student的函数(功能)
void AddStudent(Dictionary<string,int> Data)
{
    Console.WriteLine("Enter your student name");
    string StudentName = Console.ReadLine(); //用户输入学生姓名

    //"IsNullOrWhiteSpace"是一个"字符串检查函数",用来判断一个字符串是否是：
    //null(没被赋值)，空字符串，只包含空白字符(列如空格" ",制表符\t,换行\n
    if (string.IsNullOrWhiteSpace(StudentName))
    {
        Console.WriteLine("Invalid Name"); //添加或修改名字
        return; //输入结束
    }

    Console.WriteLine("Enter your student marks(0-100):");
    //防止用户输入abc导致崩溃        //进入marks的值   //确认 marks 有没有在100以内
    if (int.TryParse(Console.ReadLine(), out int marks) && marks >= 0 && marks <= 100)
    {

        Data[StudentName] = marks; //把学生的名字和分数加到字典中。字典用[名字]作为Key,[分数]作为Value,
                                          //如果名字已经存在,就会更新分数
        Console.WriteLine("Student added successfully");

    }
    else
    {
        Console.WriteLine("Invalid input");
    }
}

//Edit Student Name函数
void EditStudentName(Dictionary<string,int> Data)
{
    if (Data.Count == 0) //检查有没有数据
    {
        Console.WriteLine("No student data to edit");
        return;
    }
    //打印出当前学生名单
    Console.WriteLine("===Current Student List===");
    int i = 1; //这是一个计数器，打印每个学生时的显示的序列号（1,2,3)
    
    foreach (var Student in Data) //对"data"字典里的每一组[名字→分数]逐个执行下面代码
    {
        Console.WriteLine($"{i++}.{Student.Key}-{Student.Value}");
    }
        Console.WriteLine(new string('-',40)+"\n");//重复打印40次
    
    Console.WriteLine("Enter the current student name you want to edit");
    string Oldname = Console.ReadLine(); //输入旧名字并且创建"Oldname的变量"

    if (!Data.ContainsKey(Oldname)) //检查看有没有这个名字的学生出现 
    {
        Console.WriteLine("Student not found"); //没有就执行下一步
        return;
    }

    Console.WriteLine("Enter the new name:");
    string Newname = Console.ReadLine(); //输入更改的新名字

    if (string.IsNullOrWhiteSpace(Newname)) //防止输入空白名字
    {
        Console.WriteLine("Invalid name.");
        return;
    }

    int marks = Data[Oldname]; //获取原来的分数

    Data.Remove(Oldname); //Key的名字不能修改所以必须删掉旧的记录也就是"Remove"
    Data[Newname] = marks; //新增“名字”+“分数”名字：名字当作Key+保留原来的分数

    Console.WriteLine($"Student name updated:{Oldname} → {Newname} ");
    //显示旧名字和新名字的变化
}

//让用户修改分数的函数
void EditStudentMarks(Dictionary<string,int> Data) 
{
    if ( Data.Count == 0) //检查有没有学生资料
    {
        Console.WriteLine("No student data to edit.");
        return;
    }

    //显示学生名单
    Console.WriteLine("\n===Current Student List===");
    int i = 1;//
    foreach (var student in Data) //对"data"字典里的每一组[名字→分数]逐个执行下面代码
    {
        Console.WriteLine($"{i++}.{student.Key}-{student.Value}");
    }

    Console.WriteLine(new string('-', 40)+"\n");//重复打印40次
    Console.WriteLine();

    Console.WriteLine("Enter the student name whose marks you want to edit?");
    string name = Console.ReadLine(); //让用户选要更改哪位的名字?

    if (!Data.ContainsKey(name)) //检查学生名字是否存在，"Data.ContainKey"用来检查是否有这个名字的学生,"!"表示不是,就显示"找不到学生",并结束函数
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.WriteLine("Enter the new marks (0-100):"); //输入分数
    
    //int.TryParse转换,尝试把输入的字串符换成整数
    //如果用户输入"abc"或"@@@",不会崩溃,会自动返回False
    if (int.TryParse(Console.ReadLine(), out int Newmarks) && Newmarks >= 0 && Newmarks <= 100)
    {  //检查分数范围(必须再0-100以内)
        Data[name] = Newmarks;//把旧的分数替换为新的分数
        Console.WriteLine($"{name}'s marks updated to {Newmarks}");
    }
    else
    {
        Console.WriteLine("Invalid marks");
    }
}

void DeleteStudent(Dictionary<string,int>Data)
{
    if( Data.Count == 0 ) //防止用户在没有资料时删除,避免报错
    {
        Console.WriteLine("No student data to delete.");
        return;
    }

    Console.WriteLine("\n===Current Student List===");
    int i = 1;
    foreach (var student in Data)//遍历所有学生
        Console.WriteLine($"{i++}.{student.Key} - {student.Value}");
    Console.WriteLine(new string('-' , 40));

    Console.WriteLine("Enter the student name you want to delete:");
    string name = Console.ReadLine();
    
    if (!Data.ContainsKey(name)) //用来检测该学生是否存在于Data中
    {
        Console.WriteLine("Student not found");
        return;
    }

    Console.Write($"Are you sure you want to delete {name}'s record(Y/N):");
    string confirm = Console.ReadLine().ToUpper(); //询问用户是否删除,Toupper把输出转成大写,让"y"或"Y"都能识别

    if ( confirm == "Y" || confirm == "YES" ) 
    {
        Data.Remove(name);
        Console.WriteLine($"{name}'s record deleted successfully");
    }
    else //如果是"N"或"NO"就提示取消删除
    {
        Console.WriteLine("Deletion cancelled.");   
    }

}

//打印数据
void PrintSummary(Dictionary<string, int> data)
{
    Console.Clear();

    if (data.Count == 0)
    {
        Console.WriteLine("No student data entered");
        return;
    }

    var table = new ConsoleTable("Student name", "Marks", "Grade");//这里使用Console.Table(表格)的方式呈现
    int total = 0, passcount = 0, failcount = 0;
    //创建总数变量,创建及格变量,创建不及格变量

    foreach (var student in data) //遍历每个学生并计算统计值
    {
        string grade = Getgrade(student.Value);  //调用自己写的函数"Getgrade()"来判断成绩等级
        table.AddRow(student.Key, student.Value, grade); //把学生加入表格
        total += student.Value; //计算总分
        if (student.Value >= 40) //如果学生分数大于等于40就是及格(passcount+1),反之就是不及格(failcount+1)
            passcount ++;
        else 
            failcount ++;
    }

    PrintCenteredTableTitle("Student Data Summary", table);//打印成绩表
    
    //以下是统计数据
    int Highestmark = data.Values.Max(); //data是dictionary<string,int>,data.Values是所有学生的"分数部分",Max()会自动找出最高分
    int Lowestmark = data.Values.Min(); //min同理就是找出分数最低的部分
    double average = total / (double)data.Count; //Total就是之前累计加起来的分数,data.count就是学生的总人数
    
    //接下来就是要找出分数最高的是谁,创建一个TopStudent变量,从data字典中寻找符合(x.Value == highestmark)并且取出它的名字(key)
    string TopStudent = data.First(x => x.Value == Highestmark).Key;
    string LowStudent = data.First(x => x.Value == Lowestmark).Key;


    string Topgrade = Getgrade(Highestmark);
    string Lowgrade = Getgrade(Lowestmark);

    //Summary 表 
    var summary = new ConsoleTable("Category", "Value");

    //每个summary.Addrow就是往表格里添加一行
    summary.AddRow("Highest Marks",$"{TopStudent} - {Highestmark}({Topgrade})");
    summary.AddRow("Lowest Marks",$"{LowStudent} - {Lowestmark} ({Lowgrade})");
    summary.AddRow("Total Students", data.Count);
    summary.AddRow("Total Passed", passcount);
    summary.AddRow("Total Failed", failcount);
    summary.AddRow("Average Marks", $"{average:F2}");

    PrintCenteredTableTitle("Summary Report", summary); //调用"PrintCenteredTableTitle"的函数居中

    Console.WriteLine();
    Console.WriteLine("Press any key to return to menu...");
    Console.ReadKey();
}


//居中函数
void PrintCenteredTableTitle(string Title,ConsoleTable Table)
{
    string TableStr = Table.ToString().Replace("\r", "").Trim();//ConsoleTable不是直接打印的对象,它的内部存的是格式化后的表格数据,并使用".ToString"变成一个完整的字符串.
    string[] lines = TableStr.Split('\n', StringSplitOptions.RemoveEmptyEntries); //把整张表格(一个长字符串),分割成一行一行的文字
    //"tableStr.Split('\n')"以换行\n为界,把整段表格分割成多行
    //"StringSplitOptions.RemoveEmptyEntries",去掉所有空的行,只保留真正有内容的行
    int TableWidth = lines.Max(l => l.Length);//计算表格的宽度,这行取出所有行中"最长的一行长度"

    string line = new string ('=',TableWidth);//创建一个"==="的线,长度跟表格一样长

    //计算出标题的左边需要空几格,"Math.Max"是防止负数(以防万一表格太窄)
    int leftPadding = Math.Max((TableWidth - Title.Length) / 2,0);//计算出标题的左边需要空几格
    string Centeredtitle = new string (' ',leftPadding)  + Title; 
    //再加上标题本身形成居中的效果

     Console.WriteLine(line);
     Console.WriteLine(Centeredtitle);
     Console.WriteLine(line);
     Console.WriteLine(TableStr);
}
string Getgrade (int marks) //定义一个函数,参数是分数,返回一个字符串(等级)
{
    if (marks >= 80)
    {
        return "A";
    }
    else if (marks >= 70)
    {
        return "B";
    }
    else if (marks >= 60)
    {
        return "C";
    }
    else if (marks >= 50)
    {
        return "D";
    }
    else if (marks >= 40)
    {
        return "E";
    }
    else
    {
        return "F";
    }
   
}