using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic4Questions
{
    public static IEnumerable<Question> All() =>
    [
        Q(1, "Which can cools fastest?",
            "A student investigates how the type of surface affects how quickly a hot object transfers thermal energy by radiation.\n\nShe has two identical metal cans. One can is painted matt black. The other can is shiny silver.",
            Mcq("(a)", "Air above a hot radiator rises. Which statement explains why?",
                ["The air particles get bigger when they are heated",
                 "The hot air is less dense than the cooler air around it",
                 "Heat always rises",
                 "The hot air has more mass than the cooler air"], 'B',
                "When air is heated its particles move faster and spread out, so the hot air expands and becomes less dense – it floats up and cooler, denser air sinks to take its place (a convection current). A is wrong: the particles themselves do not get bigger. C is wrong: it is the hot (less dense) fluid that rises, not 'heat'. D is wrong: the mass does not increase."),
            Part("(b)", "Describe how the student could use the two cans to investigate which surface transfers energy by radiation faster.\n\nYou should include the measurements she should make and the variables she should keep the same.", 4,
                M("Fill both cans with the [[same volume]] of hot water", "allow same mass of water"),
                M("The water in each can starts at the [[same temperature]]"),
                M("Measure the temperature of the water with a [[thermometer]]", "allow temperature probe / data logger"),
                M("Take readings at regular time intervals, e.g. every minute", "allow measure the temperature after the same fixed time, e.g. 10 minutes"),
                M("Put a lid on each can to reduce energy transfer from the top by convection / evaporation"),
                M("Stand both cans in the same place, on the same insulating surface, away from draughts"),
                M("Compare the temperature drops – the can with the larger drop in the same time is the better emitter")
            ).Lead("Any four from:").Tip("Always name the measuring instrument and say which variables you keep the same – these are the easiest practical marks."),
            Part("(c)(i)", "The graph shows the student's results.\n\nUse the graph to find the decrease in temperature of each can in the first 10 minutes.", 2,
                M("Matt black can: 80 − 56 = [[24 °C]]", "allow 23–25 °C"),
                M("Shiny silver can: 80 − 68 = [[12 °C]]", "allow 11–13 °C")
            ).Img("t4-cooling-cans"),
            Part("(c)(ii)", "Explain what these results show about the two surfaces.", 2,
                M("The matt black surface is a [[better emitter]] of (infrared) radiation", "allow the shiny surface is a poorer emitter; do not accept 'better absorber'"),
                M("Because the black can's temperature fell by more (about twice as much) in the same time", "ECF from (c)(i)")),
            Part("(d)", "A vacuum flask keeps a drink hot for many hours. It has:<br>• a double glass wall with a vacuum between the two layers<br>• silvered (shiny) surfaces on the glass walls<br>• a plastic stopper in the top.\n\nExplain how these features reduce energy transfer from the hot drink.", 3,
                M("The [[vacuum]] stops energy transfer by conduction (and convection) because there are no particles in it"),
                M("The [[silvered]] surfaces reflect infrared radiation back towards the drink", "allow shiny surfaces are poor emitters of radiation"),
                M("The stopper stops [[convection]] currents carrying hot air out of the top", "allow stops evaporation"),
                M("Plastic is a poor conductor / good insulator, so little energy is conducted through the stopper")
            ).Lead("Any three from:").Tip("Link each feature to ONE named method of energy transfer – conduction, convection or radiation.")
        ).Lv(Medium),

        Q(1, "Roller coaster",
            "A roller coaster car and its passengers have a total mass of 600 kg.\n\nA chain lift pulls the car up a slope from the station to the top of the first hill, which is 45 m above the ground.\n\nUse g = 10 N/kg.",
            Mcq("(a)", "The chain lift pulls the car up the slope at a constant speed. Which energy store of the car increases?",
                ["chemical", "elastic", "gravitational", "kinetic"], 'C',
                "The car gets higher, so energy is transferred to its gravitational potential energy store. D is wrong: the speed is constant, so the kinetic store does not change. A is wrong: the car is not a fuel – any chemical store is at the power station. B is wrong: nothing is being stretched or squashed."),
            Calc("(b)", "Calculate the gravitational potential energy gained by the car when it reaches the top of the hill.", 2, "J",
                M("Substitution: GPE = 600 × 10 × 45", "you must recall GPE = m × g × h – it is not given"),
                M("Evaluation: GPE = [[270 000 J]]", "allow 270 kJ or 2.7 × 10⁵ J; allow full credit for correct answer with no working")),
            Calc("(c)(i)", "The chain lift pulls the car 75 m along the track with a constant force of 3600 N.\n\nCalculate the work done by the chain lift.", 2, "J",
                M("Substitution: work done = 3600 × 75", "you must recall work done = force × distance moved"),
                M("Evaluation: work done = [[270 000 J]]", "allow 270 kJ")
            ).Tip("Notice this equals the GPE gained – work done is the same as energy transferred."),
            Calc("(c)(ii)", "The chain lift takes 30 s to pull the car to the top.\n\nUse the formula<br><strong>power = work done ÷ time taken</strong><br>to calculate the useful power output of the chain lift motor.", 2, "W",
                M("Substitution: power = 270 000 ÷ 30", "ECF from (c)(i)"),
                M("Evaluation: power = [[9000 W]]", "allow 9 kW; −1 if the answer is given in kW with the unit W")),
            Calc("(d)", "The car starts from rest at the top of the hill and rolls down to the bottom of the drop, which is at ground level.\n\nAssume that no energy is wasted. Calculate the maximum possible speed of the car at the bottom of the drop.", 3, "m/s",
                M("Kinetic energy at the bottom = GPE lost = 270 000 J", "ECF from (b)"),
                M("Substitution into KE = ½ × m × v²: 270 000 = ½ × 600 × v²", "you must recall KE = ½ × m × v²"),
                M("Rearrangement and evaluation: v² = 900, so v = [[30 m/s]]", "900 (forgetting to square root) scores 2 marks; allow full credit for correct answer with no working")),
            Part("(e)", "The actual speed of the car at the bottom of the drop is less than the answer to (d).\n\nExplain why.", 2,
                M("Work is done against [[friction]] / air resistance (drag)"),
                M("Some energy is transferred to the [[thermal]] store of the car, track and surroundings", "allow energy is dissipated by heating / as sound; do not accept 'energy is lost' or 'used up' on its own"),
                M("So less energy is transferred to the kinetic store than the GPE lost")
            ).Lead("Any two from:").Tip("Never just say energy is 'lost' – say which store it is transferred to.")
        ).Img("t4-roller-coaster").Lv(Hard),

        Q(2, "Generating electricity",
            "Many countries generate most of their electricity in power stations that burn natural gas.",
            Part("(a)", "Describe the energy transfers that take place in a gas-fired power station to generate electricity.", 3,
                M("Energy in the [[chemical]] store of the gas is transferred by heating (burning) to the thermal store of water"),
                M("The water boils to make high-pressure [[steam]]"),
                M("The steam turns a [[turbine]] – energy is transferred mechanically to the kinetic store of the turbine"),
                M("The turbine turns a [[generator]], which transfers the energy [[electrically]]")
            ).Lead("Any three from:"),
            Part("(b)(i)", "State the equation linking efficiency, useful energy output and total energy output.", 1,
                M("efficiency = (useful energy output ÷ total energy output) × 100%", "allow without × 100%; allow 'total energy input' for 'total energy output'; allow rearrangements")),
            Calc("(b)(ii)", "The Sankey diagram shows the energy transfers in the power station every second.\n\nCalculate the efficiency of the power station.", 3, "%",
                M("Useful electrical output = 800 − 400 − 80 = [[320 MJ]]"),
                M("Substitution: efficiency = 320 ÷ 800 (× 100)", "ECF from an incorrect useful output"),
                M("Evaluation: efficiency = [[40%]]", "allow 0.40 (as a decimal, with no % sign); allow full credit for correct answer with no working")
            ).Img("t4-sankey").Tip("The arrows on a Sankey diagram must add up: input = useful output + all the wasted outputs."),
            Part("(c)", "The government plans to close the gas-fired power station. It will replace it with a large wind farm and a solar farm that uses solar cells.\n\nDiscuss the advantages and disadvantages of this plan.", 5,
                M("Wind and sunlight are [[renewable]] – they will not run out", "do not accept 'reusable'"),
                M("No [[carbon dioxide]] (greenhouse gas) is released when generating electricity, so there is less contribution to global warming / climate change"),
                M("No other air pollution (e.g. sulfur dioxide / acid rain) is produced when generating"),
                M("There is no fuel to buy, so running costs are low"),
                M("Wind turbines only generate when the wind blows – the output is [[unreliable]] / depends on the weather"),
                M("Solar cells generate no electricity at night and less on cloudy days"),
                M("A very large area of land / many turbines and panels are needed to replace one power station"),
                M("Wind turbines can be noisy, spoil the view or harm birds"),
                M("High cost to build / set up", "allow expensive initial cost"),
                M("Supply cannot be increased quickly to meet demand (unlike gas), so back-up or energy storage is needed")
            ).Lead("Any five from (for full marks include at least one advantage and one disadvantage):").Tip("'Discuss' means give both sides – advantages AND disadvantages.")
        ).Lv(Hard),
    ];
}
