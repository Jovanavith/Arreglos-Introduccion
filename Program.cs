using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos_Introduccion
{
    class Program
    {
        static void Main(string[] args)

        {
          
            {
                
                int[] nums1 = { 1, 2, 2, 1 };
                int[] nums2 = { 2, 2 };

                int[] resultado = new int[Math.Min(nums1.Length, nums2.Length)];
                int cantidad = 0; 

                for (int i = 0; i < nums1.Length; i++)
                {
                    bool encontradoEnNums2 = false;

                    for (int j = 0; j < nums2.Length; j++)
                    {
                        if (nums1[i] == nums2[j])
                        {
                            encontradoEnNums2 = true;
                            break; 
                        }
                    }

                    if (encontradoEnNums2)
                    {
                        bool yaEstaEnResultado = false;

                        for (int k = 0; k < cantidad; k++)
                        {
                            if (resultado[k] == nums1[i])
                            {
                                yaEstaEnResultado = true;
                                break;
                            }
                        }
                       
                        if (!yaEstaEnResultado)
                        {
                            resultado[cantidad] = nums1[i];
                            cantidad++;
                        }
                    }
                }

                Console.WriteLine("Números en la intersección:");
                for (int i = 0; i < cantidad; i++)
                {
                    Console.Write(resultado[i] + " ");
                }
            }
        }
    }
}
