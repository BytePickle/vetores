algoritmo "salarios"
var
 salario: vetor[1..10] de real
 i: inteiro
inicio
 para i de 1 ate 10 faca
 escreva("Salário: ")
 leia(salario[i])
 fimpara
 para i de 1 ate 10 faca
 salario[i] <- salario[i] * 1.05
 fimpara
 escreval("Salários reajustados:")
 para i de 1 ate 10 faca
 escreval(salario[i])
 fimpara
fimalgoritmo