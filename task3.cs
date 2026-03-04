using System;
using System.Text;
namespace test
{
    class Program
    {
        public int num;
        static void Main()
        {
            // q1

            /*Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            try
            {
                int number1 = int.Parse(input);
                Console.WriteLine("Using int.Parse: " + number1);

                int number2 = Convert.ToInt32(input);
                Console.WriteLine("Using Convert.ToInt32: " + number2);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }

            /////////////////////////////////////////////////////////////////////
             int.Parse(null) -> بيطلع  ArgumentNullException (Error).
            Convert.ToInt32(null) -> بيرجع  0 ومبيطلعش Error.
             يعني  Convert.ToInt32 أأمن شوية مع القيم الـ null، إنما int.Parse لازم القيمة تبقى مش null
            ///////////////////////////////////////////////////////////////////////
             */








            //q2

            /* Console.Write("Enter a number: ");
             string input = Console.ReadLine();

             int number;

             if (int.TryParse(input, out number))
             {
                 Console.WriteLine("Valid number: " + number);
             }
             else
             {
                 Console.WriteLine("Error: Invalid input. Please enter a valid integer.");

             }

             /////////////////////////////////////////////////////////////
             /// TryParse
             /// أحسن في البرامج اللي المستخدم بيتعامل معاها لأنه مش بيطلع Exception لو الإدخال غلط، لكن بيرجع false بس، فده بيخلي البرنامج ما يقعش وسهل نعرض رسالة خطأ للمستخدم
             /// Parse
             /// لو المستخدم دخل حاجة غلط هيطلع Exception وممكن البرنامج يقفل لو مش متعاملين معاه.
             /// عشان كده TryParse أأمن وأسلس في التطبيقات اللي فيها تعامل مباشر مع المستخدم
             ///////////////////////////////////////////////////////////////////


            */



            //q3

            /* object x;

             x = 5;
             Console.WriteLine("int hash: " + x.GetHashCode());

             x = "basmala";
             Console.WriteLine("string hash: " + x.GetHashCode());

             x = 3.14;
             Console.WriteLine("double hash: " + x.GetHashCode());



             ////////////////////////////////////////////
             ///GetHashCode()
             ///بيرجع رقم بيمثل الكائن، والرقم ده بيتستخدم علشان يساعد البرنامج يلاقي ويخزن البيانات بسرعة في حاجات زي الـ Dictionary.
             //////////////////////////////////////////
             */


            //q4

            /* Program a = new Program();
            a.num = 10;

            Program b = a;

            Console.WriteLine("before change:");
            Console.WriteLine("a.num = " + a.num);
            Console.WriteLine("b.num = " + b.num);

            b.num = 99;

            Console.WriteLine("after change:");
            Console.WriteLine("a.num = " + a.num);
            Console.WriteLine("b.num = " + b.num);


            /////////////////////////////////////////////////////////
            ///لما يكون عندنا reference equality، ده معناه إن المتغيرين مش مجرد قيم متساوية، لكن الاتنين بيشاوروا على نفس المكان في الذاكرة.
            ///عشان كده أي تعديل في واحد بيأثر على التاني
            /////////////////////////////////////////////////////
      
            
            */


            //q5
            /* string s = "Hi";

             Console.WriteLine("before: " + s.GetHashCode());

             s = s + " Willy";

             Console.WriteLine("after: " + s.GetHashCode


             /////////////////////////////////////////////
             ///بيحافظ على الأمان → الكائنات المشتركة مش هتتغير فجأة.
             ///بيسهل الـ hashing → لأن الـ HashCode ثابت للكائن
             ///يقلل المشاكل في multi-threading → لما أكتر من thread يستخدم نفس string، مش هيحصل تعديل مفاجئ.
             //////////////////////////////////////////////////////

             */


            //q6

            /* StringBuilder sb = new StringBuilder("Hi");

             Console.WriteLine("before: " + sb.GetHashCode());

             sb.Append(" Willy");

             Console.WriteLine("after: " + sb.GetHashCode());

             Console.WriteLine("value: " + sb.ToString());

             ////////////////////////////
             ///StringBuilder أسرع وأوفر في الذاكرة من string لأنها بتعدل على نفس الكائن بدل ما تعمل نسخة جديدة كل مرة.
             /////////////////////////

             */







            //q7
            //لأن StringBuilder بتعدل على نفس الكائن مباشرة بدل ما تعمل نسخة جديدة زي الـ string، فده بيخليها أسرع لما يكون فيه تعديلات كبيرة على النصوص.






            //q8
            /* Console.WriteLine("enter first number: ");
             int n1 = int.Parse(Console.ReadLine());

             Console.WriteLine("enter second number: ");
             int n2 = int.Parse(Console.ReadLine());

             int sum = n1 + n2;

             Console.WriteLine("Sum is " + n1 + "+" + n2 + "=" + sum);

             Console.WriteLine(string.Format("Sum is {0}+{1}={2}", n1, n2, sum));

             Console.WriteLine($"Sum is {n1}+{n2}={sum}");

             //////////////////////////////////////////////////////
             ///String interpolation ($"...") هو الأكثر استخدامًا لأنه أوضح، أسهل للكتابة، وبيخلي الكود مقروء أكتر من concatenation أو string.Format.
             /////////////////////////////////////////////////////

             */


            //q9

            /*
            StringBuilder sb = new StringBuilder();

            sb.Append("Hello World");
            Console.WriteLine("after append: " + sb);

            sb.Replace("World", "Willy");

            sb.Insert(6, "Dear ");
            Console.WriteLine("after insert: " + sb);

            sb.Remove(0, 6);
            Console.WriteLine("after remove: " + sb);


            //////////////////////////////////////////////////////////////
            ///StringBuilder معمول علشان يقدر يعدل على النصوص جوه نفس الكائن بدل ما يعمل نسخة جديدة كل مرة زي الـ string، وده بيخلي التعديلات الكتيرة أسرع وأوفر في الذاكرة.
            /////////////////////////////////////////////////////////////////
          
            */






            //<<<<<<<<<<<<<<<<<<<<<<<<BONUS>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>


            //5- what meant by user defined constructor and its role in initialization
            ////////////////////////////////////////////////////////////////
            ///User-defined constructor هو constructor بنكتبه إحنا في الكلاس، مش اللي الـ C# بتعمله أوتوماتيكي.
            ///دوره: تهيئة الكائن  بقيم محددة وقت الإنشاء، بدل ما يبقى كله افتراضي
            ///لو مفيش constructor بنكتب كائن زي new Person() → كل القيم هتكون افتراضية (null للأشياء و0 للأرقام).
            ///ما نكتب user-defined constructor → نقدر نحدد القيم اللي عايزينها أول ما الكائن يتخلق.
            //////////////////////////////////////////////////////////////////////
            ///






            //6- compare between Array and Linked List
            /////////////////////////////////////////////////////
            ///Array: العناصر متخزنة جنب بعض في الذاكرة، الوصول لأي عنصر سريع، لكن الإضافة والحذف صعب
            ///Linked List: العناصر متفرقة في الذاكرة وكل عنصر بيشاور على اللي بعده، الوصول أبطأ، لكن الإضافة والحذف أسهل وسريع.
            ///////////////////////////////////////////////////////
        }


    }
    
}