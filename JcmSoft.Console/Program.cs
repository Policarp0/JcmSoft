using JcmSoft.Domain.Entities;
using JscmSoft.EFCore.Context;


AppDbContext context = new AppDbContext();

//Console.WriteLine("Deletando banco..\n");
//context.Database.EnsureDeleted();

Console.WriteLine("Criando banco...\n");
context.Database.EnsureCreated();

Console.WriteLine("Criando e salvando departamento teste..\n");
Departamento departamento = new Departamento { Nome="manoella", Descricao="bidi"};

context.departamentos.Add(departamento);
context.SaveChanges();