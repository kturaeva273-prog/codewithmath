using System;
using System.Linq.Expressions;

namespace Project {
    class Project
    {
        static void Main(string[] args) {
            int score = 10;
            Console.WriteLine("Веддите ответ: 3 + 2");
            string answer1 = Console.ReadLine();
            if (answer1 == "5")
            {
                score += 10;
                Console.WriteLine("you is right");
            }
            else
            {
                score -= 10;
                Console.WriteLine("you not right");
            }
            Console.WriteLine("Введите ответ: 5 * 3 = ?");
            string answer2 = Console.ReadLine();
            if (answer2 == "15")
            {
                score += 10;
                Console.WriteLine("you is right");
            }
            else
            {
                score -= 10;
                Console.WriteLine("you not right");
            }
            Console.WriteLine("3 queastion: 4 * 6 = ?");
            string answer3 = Console.ReadLine();
            if (answer3 == "24")
            {
                score += 10;
                Console.WriteLine("you is right");
            }
            else
            {
                score -= 10;
                Console.WriteLine("you not right");
            }
                if (40 == score)
            {
                Console.WriteLine("your point is 5");
            }
            else if (36 <= score)
            {
                Console.WriteLine("your point is 4");
            }
            else if (30 < score)
            {
                Console.WriteLine("your point is 3");
            }
            else
            {
                Console.WriteLine("your point is 2");
            }
            
                
            
            Console.WriteLine($"your score is {score}");
            

            
            

            
               
            }
        }
    }

    
    

        
    

