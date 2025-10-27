using System;

namespace math
{
    class Program : Number
    {
        static void Main(string[] args)
        {



            Console.WriteLine("numder: ");


            int n = Convert.ToInt32(Console.ReadLine());


            int x = (n / 2);


            int x1 = x;
            int x2 = x;


            for (int f = x1; f >= 2; --f){

              

                int x11 = Number.Math(x1);
                int x12 = Number.Math(x2);



                if (x11 == 0 && x12 == 0)
                {
                    Console.WriteLine("{" + x1 + "," + x2 + "}");  
                }

                --x1;
                ++x2; 

                if (x1 == 1)
                {

                    break;
                }



            }
        }
    }

    public class Number
    {
        public static int Math(int s)
        {


            int n = s;
            int k1 = s;

            for (int i = n ; i >= 1 ; i--)
            {



                --k1;
                int v = n % k1;

                if (k1 == 1)
                {
                    int t = 0;
                    return t;
                    
                }

                else if (v == 0)
                {
                    int t = 1;
                    return t;
                }
                
            }
            
            return 0;
        }   
    }
}



