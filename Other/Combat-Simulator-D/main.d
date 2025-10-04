module main;

import std.stdio;
import std.random;
import std.conv;
import std.string;

void main(string[] args)
{
	// Two Armies
	// Attack - Chance to hit
	// Health
	// Power - How much health is depleted
	// He probably wants you to do it with loops only, so no arrays and Structs

	/// Dalek stats
	float DalekAttack = 0.25;
	int DalekHealth = 14;
	int DalekPower = 5;

	/// Margie Stats
	float MargieAttack = 0.42;
	int MargieHealth = 12;
	int MargiePower = 2;

	/// Get how many thing each army has
	writeln("*** Daleks vs Margies ***");
	write("Enter how many Daleks there are: ");
	int AmountOfDaleks = to!int(readln().chomp());
	int DaleksAlive = AmountOfDaleks;

	write("Enter how many Margies there are: ");
	int AmountOfMargies = to!int(readln().chomp());
	int MargiesAlive = AmountOfMargies;

	/// Used to keep track of who's attacking
	bool DalekTurn = false;

	/// Keep track of the current soldier's health
	int CurrentDalekHealth = DalekHealth;
	int CurrentMargieHealth = MargieHealth;

	/// Keep going until one of the armies have lost all of their armies
	while(MargiesAlive > 0 && DaleksAlive > 0)
	{
		/// Change who's turn it is(Daleks always start first)
		DalekTurn = !DalekTurn;

		/// Get the RNG roll 0.0f..1.0f
		float RNG = uniform(cast(float)0, cast(float)1);

		/// If it's the Dalek's turn, check if the RNG roll is between 0.0f and DalekAttack, if it is, subtract DalekPower from the current Margie's health
		if(DalekTurn && RNG <= DalekAttack)
		{
			CurrentMargieHealth -= DalekPower;
		}
		/// Otherwise, do the same for Margie
		else if(MargieTurn && RNG <= MargieAttack)
		{
			CurrentDalekHealth -= MargiePower;
		}

		/// Check to see if we need to kill off a Margie/Dalek, and then reset the health value, aka moving in the next soldier to attack
		if(CurrentMargieHealth <= 0)
		{
			MargiesAlive -= 1;
			CurrentMargieHealth = MargieHealth;
		}
		else if(CurrentDalekHealth <= 0)
		{
			DaleksAlive -= 1;
			CurrentDalekHealth = DalekHealth;
		}

		/// Debug info
		//writeln("RNG: ", RNG, " | DalekTurn: ", DalekTurn);
	}

	/// Print the victory message for whomever won
	if(MargiesAlive == 0)
	{
		writeln("\nThe Daleks have conquered the world!");
	}
	else
	{
		writeln("\nMargie has won, now, to kill the ultimate enemy... the TRAINS!");
	}

	/// Print out the end results
	writeln("End Results: ", MargiesAlive, " Margies. ", DaleksAlive, " Daleks");
	readln();
}