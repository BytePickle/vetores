algoritmo "soma_vetores"
var
 v1, v2, v3: vetor[1..10] de inteiro
 i: inteiro
inicio
 escreval("Vetor 1:")
 para i de 1 ate 10 faca
 leia(v1[i])
 fimpara
 escreval("Vetor 2:")
 para i de 1 ate 10 faca
 leia(v2[i])
 fimpara
 para i de 1 ate 10 faca
 v3[i] <- v1[i] + v2[i]
 fimpara
 escreval("Vetor resultado:")
 para i de 1 ate 10 faca
 escreval(v3[i])
 fimpara
fimalgoritmo