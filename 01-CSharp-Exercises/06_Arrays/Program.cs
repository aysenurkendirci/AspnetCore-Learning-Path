using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  string[] cities = new string[5];

            #region 1) Basit Dizi Yazdırma 
            //string[] colors = { "Sarı", "Kırmızı", "Beyaz", "Mavi", "Yeşil", "Turuncu", "Pembe" };
            //for (int i = 0; i < colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}
            #endregion

            #region 2) Şarta Göre Filtreleme
            //int[] numbers = { 4, 85, 96, 85, 153, 125, 15626, 4556 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}
            #endregion

            #region 3) En Büyük Sayıyı Bulma 
            //int[] myArray = { 3, 5, 8, 56, 15, 125, 1, 268, 8, 36, 98, 47, 65, 359 };
            //int maxNumber = myArray[0];
            //for (int i = 0; i < myArray.Length; i++)
            //{
            //    if (myArray[i] > maxNumber)
            //    {
            //        maxNumber = myArray[i];
            //    }
            //}
            //Console.WriteLine("Maksimum: " + maxNumber);
            #endregion

            #region 4) Dizi Uzunluğu (Length)
            //string[] persons = { "Nur", "Ali", "Yunus" };
            //Console.WriteLine(persons.Length);
            #endregion

            #region 5) Sıralama (Küçükten Büyüğe)
            //int[] arrSort = { 45, 5, 96, 12, 74 };
            //Array.Sort(arrSort);
            //Console.WriteLine("Sıralı: " + string.Join(", ", arrSort));
            #endregion

            #region 6) İstenen Değerin İndeksini Bulma
            //string[] customers = { "ali", "ahmet", "mehmet", "sefa" };
            //int index = Array.IndexOf(customers, "ali");
            //Console.WriteLine(index);
            #endregion

            #region 7) Min/Max Hızlı Bulma
            //int[] numbers2 = { 45, 85, 96, 63, 74 };
            //Console.WriteLine("Max: " + numbers2.Max() + "  Min: " + numbers2.Min());
            #endregion


            #region A) Kullanıcıdan Dizi Oluşturma
            //Console.Write("Kaç elemanlı dizi? ");
            //int n = int.Parse(Console.ReadLine());
            //int[] userArr = new int[n];
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"userArr[{i}] = ");
            //    userArr[i] = int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine("Dizi: " + string.Join(", ", userArr));
            #endregion

            #region B) Çift mi Tek mi Kontrolü
            //int[] nums = { 10, 11, 12, 13, 14, 15 };
            //for (int i = 0; i < nums.Length; i++)
            //{
            //    if (nums[i] % 2 == 0)
            //        Console.WriteLine($"{nums[i]} → Çift");
            //    else
            //        Console.WriteLine($"{nums[i]} → Tek");
            //}
            #endregion

            #region C) Dizi Toplamı ve Ortalama
            //int[] sample = { 2, 5, 7, 10 };
            //int sum = 0;
            //for (int i = 0; i < sample.Length; i++)
            //{
            //    sum += sample[i];
            //}
            //double avg = (double)sum / sample.Length;
            //Console.WriteLine("Toplam: " + sum);
            //Console.WriteLine("Ortalama: " + avg.ToString("0.00"));
            #endregion

            #region D) Kullanıcıdan 2 Dizi Al ve Eleman Bazlı Topla/Çıkar
            //Console.Write("Eleman sayısı (iki dizi için aynı): ");
            //int k = int.Parse(Console.ReadLine());
            //int[] a = new int[k];
            //int[] b = new int[k];
            //Console.WriteLine("A dizisi:");
            //for (int i = 0; i < k; i++)
            //{
            //    Console.Write($"A[{i}]= ");
            //    a[i] = int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine("B dizisi:");
            //for (int i = 0; i < k; i++)
            //{
            //    Console.Write($"B[{i}]= ");
            //    b[i] = int.Parse(Console.ReadLine());
            //}
            //int[] sumAB = new int[k];
            //int[] diffAB = new int[k];
            //for (int i = 0; i < k; i++)
            //{
            //    sumAB[i] = a[i] + b[i];
            //    diffAB[i] = a[i] - b[i];
            //}
            //Console.WriteLine("Toplam   : " + string.Join(", ", sumAB));
            //Console.WriteLine("Çıkarma  : " + string.Join(", ", diffAB));
            #endregion

            #region E) İki Boyutlu Dizi (Matris) Oluşturma ve Yazdırma
            //Console.Write("Satır sayısı: ");
            //int rows = int.Parse(Console.ReadLine());
            //Console.Write("Sütun sayısı: ");
            //int cols = int.Parse(Console.ReadLine());
            //int[,] matrix = new int[rows, cols];
            //for (int r = 0; r < rows; r++)
            //{
            //    for (int c = 0; c < cols; c++)
            //    {
            //        Console.Write($"matrix[{r},{c}] = ");
            //        matrix[r, c] = int.Parse(Console.ReadLine());
            //    }
            //}
            //// Yazdırma
            //Console.WriteLine("\nMatris:");
            //for (int r = 0; r < rows; r++)
            //{
            //    for (int c = 0; c < cols; c++)
            //    {
            //        Console.Write(matrix[r, c].ToString().PadLeft(4));
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            Console.Read();
        }
    }
}
