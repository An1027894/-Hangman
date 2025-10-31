bool full_loop = true;
while (full_loop)

{
    //make set variables true or false
    bool video_games = false;
    bool animals = false;
    bool movies = false;
    string chosen_word = "";
    int number_of_letter = 0;
    int live = 6;
    //randomize the word
    Random game_guess = new Random();

    //ask the user to make what catgory to guess from
    Console.Write("Please choose a category to guess from: ");
    Console.WriteLine("video game(1), animal(2), or movie(3)");
    string category = Console.ReadLine() + "";

    //stis storge all the word the user can guess dependoing on the category
    string[] video_games_list = { "Wobbly Life", "Henry Halfhead", "Little Problems", "Amber Isle", "Despelote" , "Miniatures" , "CloverPit" , "Skyward Grove" , "Out of Words" , "Bundle of Joy" , "Care Bears: Unlock the Magic" , "AI Limit" , "Balatro" , "Wheel"};
    string[] animals_list = { "Axolotl", "Aye-Aye", "Maned Wolf", "Fossa", "Saiga Antelope" , "Okapi" , "Pangolin" , "Blobfish" , "Bat-Eared Fox" , "Barreleye Fish" , "Blue-Tongued Skink" , "Guianan Cock-of-the-rock" , "Spectral Bat"};
    string[] movies_list = { "The Fall", "The Fall Guy", "Edge of Tomorrow", "Super 8", "The Straight Story", "Time Bandits", "Dirty Rotten Scoundrels", "Balls of Fury", "Hugo", "Seabiscuit", "Remember the Titans", "The Rookie", "Cool Runnings", "Mrs. Doubtfire" };


    //act like a if else statment
    //deponding on the number they choose will give them differemt result
    switch (category)

    {

        case "1":

            Console.WriteLine("You chosen video game!");
            chosen_word = video_games_list[game_guess.Next(video_games_list.Length)].ToLower();
            number_of_letter = chosen_word.Length;
            video_games = true;
            break;

        case "2":

            Console.WriteLine("You chosen animal!");
            chosen_word = animals_list[game_guess.Next(animals_list.Length)].ToLower();
            animals = true;
            break;

        case "3":

            Console.WriteLine("You chosen movie!");
            chosen_word = movies_list[game_guess.Next(movies_list.Length)].ToLower();
            movies = true;
            break;


        //if the user different pick a number thnat they were give it will ask the user again until the user choose a correct number
        default:
            Console.WriteLine("Invalid category. Please pick one of the three.");
            continue; // ask again 

    }
    //this print underscores that base on the wor/the amount number of letter a word has
    char[] underscore = new char[chosen_word.Length];
    for (int i = 0; i < chosen_word.Length; i++)
    {
        if (chosen_word[i] == ' ') // if a word has a space it will automatically put it in so the user don't have to guess it 
        {
            underscore[i] = ' ';
        }
        else if (chosen_word[i] == ':') // if a word has a : it will automatically put it in so the user don't have to guess it
        {
            underscore[i] = ':';
        }
        // assign colon to that position
        else if (chosen_word[i] == '-') // if a word has a - it will automatically put it in so the user don't have to guess it
        {
            underscore[i] = '-';
        }
        else // check all the stuff above it and will print the underscore and anything abover this code
        {
            underscore[i] = '_';
        }
    }


    while (video_games)
    {
        //this print the for statment/ the underscores __
        Console.WriteLine(new string(underscore));
        Console.WriteLine(" "); // print space for to make it easier to read
        //ask a user for a letter nut you can finsih the word from the start 
        // if you really want to try yo guess it
        Console.WriteLine("please enter a letter");
        //let the user know how many live they have
        Console.WriteLine($"Lives: " + live);
        Console.Write(">>>");
        string guess_letter = Console.ReadLine()+"".ToLower();

        //This make it so it deosn't crash after user just press enter or enter only space
        if (guess_letter == "" || guess_letter == " ")
        {
            Console.WriteLine(" ");
            Console.WriteLine("Please enter a letter!");
            continue; // skip and ask again
        }

        //this make whatever the user guess into a char
        char guess = guess_letter[0];
        bool correct = false;
        //it check if the user enter the correct word, tekk the user they guess the correct word then ask user if they want to play again
        if (chosen_word == guess_letter)
        {

            Console.WriteLine("you guess the right word");
            break;
        }

        //this check if the user only enter one letter
        //if so then it will check if it the letter the user chose was one of the letter in the word chosen

        if (guess_letter.Length == 1)
        {
            //this will replace the underscore to whatever the letter the user chose 
            //but only if was in the word 
            for (int i = 0; i < chosen_word.Length; i++)
            {
                if (chosen_word[i] == guess)
                {
                    underscore[i] = guess;
                    // this will turn the next if else statment into true 
                    // //if the for loop run
                    correct = true;

                }
            }
            Console.WriteLine("you guess the right letter");
        }

        //for statment is true it will tell the user he guess the correct letter
        if (correct)
        {
            Console.WriteLine("You guessed a correct letter!");
        }
        else //if the correct varibale is false 
             // then it will  subtract a live abd let the user know it wrong guess
             //it will also let the user know how mnay live they have left
        {
            live -= 1;
            Console.WriteLine($"Wrong guess! You lost a life. ({live} left)");
        }

        //if your live reach to 0 this code will run
        if (live == 0)
        {
            //this will let the user know that they ranout of live and they have lost
            Console.WriteLine(" ");
            Console.WriteLine("You had runout of lives");
            Console.WriteLine("your word was: " + chosen_word);
            Console.WriteLine("thank you for playing");
            Console.WriteLine(" ");
            break;
        }
    }
    while (animals)
    {
        //this print the for statment/ the underscores __
        Console.WriteLine(new string(underscore));
        Console.WriteLine(" "); // print space for to make it easier to read
        //ask a user for a letter nut you can finsih the word from the start 
        // if you really want to try yo guess it
        Console.WriteLine("please enter a letter");
        //let the user know how many live they have
        Console.WriteLine($"Lives: " + live);
        Console.Write(">>>");
        string guess_letter = Console.ReadLine()+"".ToLower();

        //This make it so it deosn't crash after user just press enter or enter only space
        if (guess_letter == "" || guess_letter == " ")
        {
            Console.WriteLine(" ");
            Console.WriteLine("Please enter a letter!");
            continue; // skip and ask again
        }

        //this make whatever the user guess into a char
        char guess = guess_letter[0];
        bool correct = false;
        //it check if the user enter the correct word, if so the user when
        if (chosen_word == guess_letter)
        {

            Console.WriteLine("you guess the right word");
            break;
        }

        //this check if the user only enter one letter
        //if so then it will check if it the letter the user chose was one of the letter in the word chosen

        if (guess_letter.Length == 1)
        {
            //this will replace the underscore to whatever the letter the user chose 
            //but only if was in the word 
            for (int i = 0; i < chosen_word.Length; i++)
            {
                if (chosen_word[i] == guess)
                {
                    underscore[i] = guess;
                    // this will turn the next if else statment into true 
                    // //if the for loop run
                    correct = true;

                }
            }
            Console.WriteLine("you guess the right letter");
        }

        //for statment is true it will tell the user he guess the correct letter
        if (correct)
        {
            Console.WriteLine("You guessed a correct letter!");
        }
        else //if the correct varibale is false 
             // then it will  subtract a live abd let the user know it wrong guess
             //it will also let the user know how mnay live they have left
        {
            live -= 1;
            Console.WriteLine($"Wrong guess! You lost a life. ({live} left)");
        }

        //if your live reach to 0 this code will run
        if (live == 0)
        {
            //this will let the user know that they ranout of live and they have lost
            Console.WriteLine(" ");
            Console.WriteLine("You had runout of lives");
            Console.WriteLine("your word was: " + chosen_word);
            Console.WriteLine("thank you for playing");
            Console.WriteLine(" ");
            break;
        }
    }
    while (movies)
    {
        //this print the for statment/ the underscores __
        Console.WriteLine(new string(underscore));
        Console.WriteLine(" "); // print space for to make it easier to read
        //ask a user for a letter nut you can finsih the word from the start 
        // if you really want to try yo guess it
        Console.WriteLine("please enter a letter");
        //let the user know how many live they have
        Console.WriteLine($"Lives: " + live);
        Console.Write(">>>");
        string guess_letter = Console.ReadLine()+"".ToLower();

        //This make it so it deosn't crash after user just press enter or enter only space
        if (guess_letter == "" || guess_letter == " ")
        {
            Console.WriteLine(" ");
            Console.WriteLine("Please enter a letter!");
            continue; // skip and ask again
        }

        //this make whatever the user guess into a char
        char guess = guess_letter[0];
        bool correct = false;
        //it check if the user enter the correct word, if so the user when
        if (chosen_word == guess_letter)
        {

            Console.WriteLine("you guess the right word");
            break;
        }

        //this check if the user only enter one letter
        //if so then it will check if it the letter the user chose was one of the letter in the word chosen

        if (guess_letter.Length == 1)
        {
            //this will replace the underscore to whatever the letter the user chose 
            //but only if was in the word 
            for (int i = 0; i < chosen_word.Length; i++)
            {
                if (chosen_word[i] == guess)
                {
                    underscore[i] = guess;
                    // this will turn the next if else statment into true 
                    // //if the for loop run
                    correct = true;

                }
            }
            Console.WriteLine("you guess the right letter");
        }

        //for statment is true it will tell the user he guess the correct letter
        if (correct)
        {
            Console.WriteLine("You guessed a correct letter!");
        }
        else //if the correct varibale is false 
             // then it will  subtract a live abd let the user know it wrong guess
             //it will also let the user know how mnay live they have left
        {
            live -= 1;
            Console.WriteLine($"Wrong guess! You lost a life. ({live} left)");
        }

        //if your live reach to 0 this code will run
        if (live == 0)
        {
            //this will let the user know that they ranout of live and they have lost
            Console.WriteLine(" ");
            Console.WriteLine("You had runout of lives");
            Console.WriteLine("your word was: " + chosen_word);
            Console.WriteLine("thank you for playing");
            Console.WriteLine(" ");
            break;
        }
    }

    // this code will run no matter what
    // after you run out of guesses or user has guessed correctly
    // this code will ask the user if they would like to play again
    while (true)
    {
        Console.WriteLine("Would you like to play again? (y/n)");
        Console.Write(">>> ");
        string play_again = Console.ReadLine() +"".ToLower();

    if (play_again == "y")
    {
        break; // breaks out of this inner loop and restarts the outer while(true)
    }
    else if (play_again == "n")
    {
            Console.WriteLine("Thanks for playing!");
            full_loop = false;
            break;
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
        continue; // asks again
    }
}
    }
