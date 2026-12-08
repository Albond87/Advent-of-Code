from z3 import *

file = open("Inputs/input07.txt", "r")
inputs = file.readlines()
file.close()

solver = Optimize()
vars = {}

for line in inputs:
    words = line.split()

    # Create x and y variables for any word which isn't a keyword or a coordinate
    for w in words:
        if (w not in ["is", "at", "from", "between", "and"]) and (',' not in w):
            if w not in vars:
                vars[w] = (Int(w+"_x"), Int(w+"_y"))

    if words[2] == "at":
        (xvar, yvar) = vars[words[0]]
        (x,y) = words[3].split(',')
        solver.add(xvar==int(x))
        solver.add(yvar==int(y))

    elif words[3] == "from":
        (xvar1, yvar1) = vars[words[0]]
        (xvar2, yvar2) = vars[words[4]]
        (dx,dy) = words[2].split(',')
        solver.add(xvar1==xvar2+int(dx))
        solver.add(yvar1==yvar2+int(dy))

    elif words[2] == "between":
        (xvar1, yvar1) = vars[words[0]]
        (xvar2, yvar2) = vars[words[3]]
        (xvar3, yvar3) = vars[words[5]]
        solver.add(xvar3-xvar1==xvar1-xvar2)
        solver.add(yvar3-yvar1==yvar1-yvar2)

solver.check()
result = solver.model()

print("SHOVEL: " + str(result[vars["SHOVEL"][0]].as_long()) + "," + str(result[vars["SHOVEL"][1]].as_long()))
print("X: " + str(result[vars["X"][0]].as_long()) + "," + str(result[vars["X"][1]].as_long()))