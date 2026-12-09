def createComment(string :str):
    if(string == ""): return ""
    # return f"/** {string.strip()} */"
    # if we go back to xml:
    return f"/// <summary> {string} </summary>\n"


from CSharpProcessing.CSComponenets.CSVariable import CSVar
from CSharpProcessing.CSComponenets.CSRecord import CSRecord
from CSharpProcessing.CSComponenets.CSFunction import CSFunction
