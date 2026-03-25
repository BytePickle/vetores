algoritmo "soma_vetor"
var
 vetor: vetor[1..10] de inteiro
 i, soma: inteiro
inicio
 soma <- 0
 para i de 1 ate 10 faca
 escreva("Digite um número: ")
 leia(vetor[i])
 soma <- soma + vetor[i]
 fimpara
 escreval("Soma total: ", soma)
fimalgoritmo