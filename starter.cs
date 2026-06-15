using System;
using System.Collections.Generic;

namespace ContactenBeheer
{
    public class Contact
    {
        public string Naam { get; set; }
        public string Telefoonnummer { get; set; }
        public string Email { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welkom bij Contacten Beheer!");
            // Hier komt de logica voor het beheren van contacten
        }
    }
}