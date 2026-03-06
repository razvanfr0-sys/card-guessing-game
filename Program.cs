using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(1100, 700, "Card Guess Game");
Raylib.SetTargetFPS(60);

int gameState = 0;
int score = 0;

// Hidden card
string cardName = "Lightning Bolt";
string manaValue = "1";
string cardType = "Instant";
string colorIdentity = "Red";
string rulesText = "Lightning Bolt deals 3 damage to any target.";

// player input
string nameInput="";
string manaInput="";
string typeInput="";
string colorInput="";

// editing flags
bool editName=false;
bool editMana=false;
bool editType=false;
bool editColor=false;

// layout
int startY = 160;
int spacing = 90;

Rectangle nameBox = new Rectangle(420,startY,260,40);
Rectangle manaBox = new Rectangle(420,startY+spacing,260,40);
Rectangle typeBox = new Rectangle(420,startY+spacing*2,260,40);
Rectangle colorBox = new Rectangle(420,startY+spacing*3,260,40);

Rectangle nameButton = new Rectangle(700,startY,100,40);
Rectangle manaButton = new Rectangle(700,startY+spacing,100,40);
Rectangle typeButton = new Rectangle(700,startY+spacing*2,100,40);
Rectangle colorButton = new Rectangle(700,startY+spacing*3,100,40);

Rectangle startButton = new Rectangle(450,320,200,70);

int clickCooldown=0;

while(!Raylib.WindowShouldClose())
{
    Vector2 mouse = Raylib.GetMousePosition();
    if(clickCooldown>0) clickCooldown--;

    // MENU
    if(gameState==0)
    {
        if(clickCooldown==0 &&
           Raylib.CheckCollisionPointRec(mouse,startButton) &&
           Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            score=0;

            nameInput="";
            manaInput="";
            typeInput="";
            colorInput="";

            gameState=1;
            clickCooldown=10;
        }
    }

    // GAMEPLAY
    if(gameState==1)
    {
        if(Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            editName = Raylib.CheckCollisionPointRec(mouse,nameBox);
            editMana = Raylib.CheckCollisionPointRec(mouse,manaBox);
            editType = Raylib.CheckCollisionPointRec(mouse,typeBox);
            editColor = Raylib.CheckCollisionPointRec(mouse,colorBox);
        }

        int key = Raylib.GetCharPressed();

        while(key>0)
        {
            if(key>=32 && key<=125)
            {
                if(editName) nameInput+=(char)key;
                if(editMana) manaInput+=(char)key;
                if(editType) typeInput+=(char)key;
                if(editColor) colorInput+=(char)key;
            }

            key=Raylib.GetCharPressed();
        }

        if(Raylib.IsKeyPressed(KeyboardKey.Backspace))
        {
            if(editName && nameInput.Length>0) nameInput=nameInput[..^1];
            if(editMana && manaInput.Length>0) manaInput=manaInput[..^1];
            if(editType && typeInput.Length>0) typeInput=typeInput[..^1];
            if(editColor && colorInput.Length>0) colorInput=colorInput[..^1];
        }

        // NAME SUBMIT
        if(clickCooldown==0 &&
           Raylib.CheckCollisionPointRec(mouse,nameButton) &&
           Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            if(nameInput.ToLower()==cardName.ToLower())
            {
                int unanswered=0;
                if(manaInput=="") unanswered++;
                if(typeInput=="") unanswered++;
                if(colorInput=="") unanswered++;

                score += 20 + unanswered*10;

                gameState=2;
            }
            else
            {
                score-=5;
            }

            clickCooldown=10;
        }

        SubmitCheck(manaButton,manaInput,manaValue,ref score);
        SubmitCheck(typeButton,typeInput,cardType,ref score);
        SubmitCheck(colorButton,colorInput,colorIdentity,ref score);
    }

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    // MENU
    if(gameState==0)
    {
        Raylib.DrawText("CARD GUESS GAME",370,120,45,Color.White);

        Raylib.DrawRectangleRec(startButton,Color.Gray);
        Raylib.DrawText("START",520,345,30,Color.White);
    }

    // GAMEPLAY
    if(gameState==1)
    {
        DrawField("Card Name",nameBox,nameButton,nameInput,editName);
        DrawField("Mana Value",manaBox,manaButton,manaInput,editMana);
        DrawField("Card Type",typeBox,typeButton,typeInput,editType);
        DrawField("Color Identity",colorBox,colorButton,colorInput,editColor);

        Raylib.DrawText("Score",930,100,30,Color.White);
        Raylib.DrawText(score.ToString(),950,140,40,Color.Green);

        Raylib.DrawText("Rules Text:",120,560,25,Color.LightGray);
        Raylib.DrawText(rulesText,120,600,22,Color.White);
    }

    // RESULTS
    if(gameState==2)
    {
        Raylib.DrawText("ROUND RESULTS",360,100,45,Color.White);

        int y = 220;

        DrawResultLine("Card Name",cardName,nameInput,y);
        y+=80;

        DrawResultLine("Mana Value",manaValue,manaInput,y);
        y+=80;

        DrawResultLine("Card Type",cardType,typeInput,y);
        y+=80;

        DrawResultLine("Color Identity",colorIdentity,colorInput,y);
        y+=120;

        Raylib.DrawText("Final Score",450,y,30,Color.White);
        Raylib.DrawText(score.ToString(),520,y+40,50,Color.Green);

        // button to the right of score
        int buttonX = 720;
        int buttonY = y + 10;

        Rectangle playAgainButton = new Rectangle(buttonX, buttonY, 200, 60);

        Raylib.DrawRectangleRec(playAgainButton,Color.Gray);
        Raylib.DrawText("Main Menu",buttonX+30,buttonY+18,25,Color.White);

        if(clickCooldown==0 &&
           Raylib.CheckCollisionPointRec(mouse,playAgainButton) &&
           Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            gameState=0;
            clickCooldown=10;
        }
    }

    Raylib.EndDrawing();
}

Raylib.CloseWindow();


// ---------- SUBMIT ----------
void SubmitCheck(Rectangle button,string input,string answer,ref int score)
{
    Vector2 mouse = Raylib.GetMousePosition();

    if(Raylib.CheckCollisionPointRec(mouse,button) &&
       Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        if(input.ToLower()==answer.ToLower())
            score+=10;
        else
            score-=5;
    }
}


// ---------- FIELD DRAW ----------
void DrawField(string label,Rectangle input,Rectangle button,string text,bool editing)
{
    Raylib.DrawText(label,(int)input.X-180,(int)input.Y+10,22,Color.White);

    Color border = editing ? Color.Green : Color.Gray;
    Raylib.DrawRectangleLinesEx(input,2,border);

    Raylib.DrawText(text,(int)input.X+10,(int)input.Y+10,20,Color.White);

    Raylib.DrawRectangleRec(button,Color.DarkGray);
    Raylib.DrawText("Submit",(int)button.X+12,(int)button.Y+10,18,Color.White);
}


// ---------- RESULT DRAW ----------
void DrawResultLine(string label,string answer,string playerInput,int y)
{
    Color resultColor;

    if(playerInput.ToLower()==answer.ToLower())
        resultColor = Color.Green;
    else
        resultColor = Color.Red;

    Raylib.DrawText(label,340,y,26,Color.White);
    Raylib.DrawText(answer,580,y,26,resultColor);
}