algoritmo "positivos"
var
 vetor: vetor[1..15] de inteiro
 i: inteiro
inicio
 para i de 1 ate 15 faca
 escreva("Digite um número: ")
 leia(vetor[i])
 fimpara
 escreval("Números positivos:")
 para i de 1 ate 15 faca
 se vetor[i] > 0 entao
 escreval(vetor[i])
 fimse
 fimpara
fimalgoritmo