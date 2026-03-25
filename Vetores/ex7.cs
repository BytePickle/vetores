algoritmo "inverter_vetor"
var
 vetor: vetor[1..10] de inteiro
 i, aux: inteiro
inicio
 para i de 1 ate 10 faca
 leia(vetor[i])
 fimpara
 para i de 1 ate 5 faca
 aux <- vetor[i]
 vetor[i] <- vetor[11 - i]
 vetor[11 - i] <- aux
 fimpara
 escreval("Vetor invertido:")
 para i de 1 ate 10 faca
 escreval(vetor[i])
 fimpara
fimalgoritmo