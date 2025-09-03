
//// metodo normal 
//int sumar(int a, int b)
//{
//    return a + b;
//}

//int restar(int a, int b) => a - b;


//// funcion anonima

//Func<int, int, int> sumar = (a, b) => a + b;   

// sintaxis de consulta 

// fuente de datos

//using System.ComponentModel;

//int[] numeros = { 1, 2, 3, 4, 5, 6, 7 };

//// consultar en la fuente de datos -> LINQ

//var pares = from n in numeros
//            where n % 2 == 0
//            select n;

//Console.WriteLine("Números pares:");
//foreach (var par in pares)

//    Console.WriteLine(par);


//sintaxis de metodo
//funcion anonima (lambda), dentro del metodo Where

//var numeroPares = numeros.Where(n => n % 2 == 0);
//Console.WriteLine("Números pares (Metodo):");
//foreach (var par in numeroPares)

//    Console.WriteLine(par);

//List<string> nombres = new () { "Ana", "Luis", "Andrea", "Beatriz" };

//var nombresConA = nombres.Where(n => n.StartsWith("A"));


//Console.WriteLine("Nombres que empiezan con A:");

//foreach (var conA in nombresConA)
//    Console.WriteLine(conA);


// fuente de datos 

using IntroduccionLINQ;

var productos = new List<Producto>
{
    new Producto { Id = 1, Nombre = "Laptop", Categoria = "Tecnologia", Precio = 999.99m },
    new Producto { Id = 2, Nombre = "Smartphone", Categoria = "Tecnologia", Precio = 800m },
    new Producto { Id = 3, Nombre = "Tablet", Categoria = "Tecnologia", Precio = 400m },
    new Producto { Id = 4, Nombre = "Silla", Categoria = "Hogar", Precio = 120.99m },
    new Producto { Id = 5, Nombre = "Taza", Categoria = "Hogar", Precio = 12.0m },
    new Producto { Id = 6, Nombre = "Teclado", Categoria = "Tecnologia", Precio = 45.0m },

};

Console.WriteLine("Sintaxis de consulta ");

// filtrar productos mayor a $50

var productosCaros = from p in productos
                         where p.Precio > 50
                         select p;

imprimir("caros > 50", productosCaros);

//filtrar productos por categoria 

var categoriaHogar = from p in productos
                     where p.Categoria == "Hogar"
                     select p;

imprimir("Categoria en Hogar", categoriaHogar);

Console.WriteLine("Sintaxis por metodos + lambdas");

// filtrar con where (lambda)

var productosCarosMetodo = productos.Where(p => p.Precio > 50m);

imprimir("caros > 50 ", productosCarosMetodo);

var categoriaHogarMetodo = productos.Where(p => p.Categoria == "Hogar").Select(p => p.Nombre);

Console.WriteLine("categoria Hogar:" + string.Join("-", categoriaHogarMetodo));

void imprimir (string titulo, IEnumerable<Producto> productos)
{
    Console.WriteLine(titulo);
    foreach (var producto in productos)
        Console.WriteLine(producto);
}