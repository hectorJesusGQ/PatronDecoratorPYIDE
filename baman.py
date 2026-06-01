def baman(bodega):
    larg=len(bodega)
    anch=len(bodega[0])
    for p in range (larg):
        for f in range (anch):
            if bodega[p][f] == ">":
                if f==anch:pass
                fx=f
                while fx!=anch:
                    fx+=1
                    if bodega[p][fx] == "B":
                        return False
                    if bodega[p][fx] == ".":
                       bodega[p][fx] = "SEE"
                    if bodega[p][fx] == "X":
                        break
                bodega[p][f]="SEE"
            if bodega[p][f] == "<":
                if f==0:pass
                l=f
                while l!=0:
                    l-=1
                    if bodega[p][l] == "B":
                        return False
                    if bodega[p][l] == ".":
                       bodega[p][l] = "SEE"
                    if bodega[p][l] == "X":
                        break
                bodega[p][f]="SEE"
            if bodega[p][f] == "^":
                if p==0:pass
                px=p
                while px!=0:
                    px-=1
                    if bodega[px][f] == "B":
                        return False
                    if bodega[px][f] == ".":
                       bodega[px][f] = "SEE"
                    if bodega[px][f] == "X":
                        break
                bodega[p][f]="SEE"
            if bodega[p][f] == "v":
                if p==larg:pass
                px=p
                while px < larg-1:
                    px+=1
                    if bodega[px][f] == "B":
                        return False
                    if bodega[px][f] == ".":
                       bodega[px][f] = "SEE"
                    if bodega[px][f] == "X":
                        break
                bodega[p][f] = "SEE"                
    if bodega[0][0] == "SEE":return False
    if bodega[0][0] == "X":return False
    lB,aB = whereBaman(bodega,larg,anch)
    return sacarBaman(bodega,lB,aB)
  
def sacarBaman(bodega, i, j, passed=set()):
    if bodega[i][j] == bodega[0][0]:
        return True
    if (i, j) not in passed and bodega[i][j] == "." and puedeBaman(bodega, i, j):
        passed.add((i, j))  

        direcciones = [[0, -1], #izquierda
                        [-1, -1], #arriba izquierda
                        [-1, 0], #arriba
                        [0, 1], #derecha
                        [-1, 1], #arriba derecha
                        [1, -1], #abajo izquierda
                        [1, 1], #abajo derecha
                        [1, 0]] #abajo

        for dir in direcciones:
            dir_i, dir_j = i + dir[0], j + dir[1]
            if puedeBaman(bodega, dir_i, dir_j):
                if sacarBaman(bodega, dir_i, dir_j, passed):
                    return True 
    return False  
  
def puedeBaman(bodega,i,j):
    filas = len(bodega)
    columnas = len(bodega[0])
    if i < 0 or j < 0 or i >= filas or j >= columnas:
      return False
    if bodega[i][j] == "SEE" or bodega[i][j] == "X":
        return False
    return True

def whereBaman(bodega,larg,anch):
    for p in range(larg):
        for f in range(anch):
          if bodega[p][f] == "B":
            return p, f
                
print(baman([[".",".",".",".",".",".","."],
             [".",".",".",".",".","B","X"],
             [".",".",".",".",".",".","."]]))

print(baman([[".","v","X",".",".",".","<"],
             [".",".",".",".","X","B","X"]
             ,[".","<","X","^",".",".","^"]]))

#es falso, falso, faaaaaaaalso 
#Esperando la resolucion de la proxima clase
#



                    


