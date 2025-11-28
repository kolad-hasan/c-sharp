using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HelloWorld
{
	public class Program
	{
		public static void Main(string[] args)
		{
		  try{
		     int[] a = { 10, 20, 30, 40, 50 };
		     for (int i=0;i<8;i++)
		    {
		     Console.WriteLine(a[i]);
		     }
		  }
		  catch(IndexOutOfRangeException e)
		  {
		    Console.WriteLine("index out of range occured");
		  }

		}
	}
}