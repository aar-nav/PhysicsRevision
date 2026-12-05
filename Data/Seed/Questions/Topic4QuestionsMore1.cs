using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic4QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        Q(1, "Energy stores around the house",
            "Energy can be stored in different ways and transferred between stores.",
            Mcq("(a)", "A rubber band is stretched across a student's fingers. Which energy store of the rubber band increases?",
                ["chemical", "elastic", "kinetic", "thermal"], 'B',
                "Stretching (or squashing) an object stores energy in its elastic potential energy store. A is wrong: no fuel or food is involved. C is wrong: the band is held still, so it has no kinetic energy. D is wrong: any temperature change is tiny and is not the main store."),
            Mcq("(b)", "Which of these is <strong>not</strong> an energy store?",
                ["electrically", "gravitational", "magnetic", "nuclear"], 'A',
                "'Electrically' is a way of transferring energy (a pathway), not a store. Gravitational, magnetic and nuclear are all energy stores named in the specification."),
            Part("(c)", "A battery-powered torch is switched on.\n\nDescribe the energy transfers that take place.", 2,
                M("Energy in the [[chemical]] store of the battery"),
                M("is transferred [[electrically]] to the lamp"),
                M("and is then transferred by [[light]] (radiation) and by heating to the surroundings", "allow energy ends up in the thermal store of the surroundings")
            ).Lead("Any two from:"),
            Part("(d)", "State the principle of conservation of energy.", 1,
                M("Energy cannot be [[created or destroyed]] – it can only be transferred from one store to another", "allow 'the total energy stays the same'; do not accept 'energy cannot be lost' on its own")),
            Mcq("(e)", "Which of these is the unit of power?",
                ["J", "N", "W", "m/s²"], 'C',
                "Power is measured in watts (W); 1 W = 1 J/s. A (joule) is the unit of energy, B (newton) is the unit of force and D is the unit of acceleration.")
        ).Lv(Easy),

        Q(1, "Stacking shelves",
            "A shop worker lifts boxes from the floor onto a shelf.\n\nEach box has a weight of 80 N. The shelf is 1.5 m above the floor.",
            Part("(a)", "State the equation linking work done, force and distance moved in the direction of the force.", 1,
                M("work done = force × distance moved", "allow W = F × d; allow rearrangements")),
            Calc("(b)", "Calculate the work done by the worker in lifting one box onto the shelf.", 2, "J",
                M("Substitution: work done = 80 × 1.5"),
                M("Evaluation: work done = [[120 J]]", "allow full credit for correct answer with no working")),
            Mcq("(c)", "Which of these is equal to the work done on the box?",
                ["the energy transferred to the box", "the power of the worker", "the weight of the box", "the speed of the box"], 'A',
                "Work done is the same as the energy transferred – here energy is transferred to the gravitational store of the box. B is wrong: power is the rate of doing work (work ÷ time). C is a force, not an energy. D is not an energy at all."),
            Calc("(d)", "The worker does a total of 2400 J of work lifting boxes in 60 s.\n\nUse the formula<br><strong>power = work done ÷ time taken</strong><br>to calculate the useful power of the worker.", 2, "W",
                M("Substitution: power = 2400 ÷ 60"),
                M("Evaluation: power = [[40 W]]", "allow full credit for correct answer with no working")
            ).Tip("Power is energy transferred EVERY SECOND, so always divide by the time in seconds.")
        ).Lv(Easy),

        Q(2, "Hydroelectric dam",
            "The diagram shows a hydroelectric power station.\n\nWater from the reservoir flows down a pipe to a turbine. The surface of the reservoir is 80 m above the turbine.\n\nUse g = 10 N/kg.",
            Mcq("(a)", "Which energy store of the water in the reservoir is used to generate electricity?",
                ["chemical", "gravitational", "nuclear", "thermal"], 'B',
                "The water is high up, so it has energy in its gravitational potential energy store, which is transferred as it falls. A, C and D are wrong: no fuel is burned, no nuclear reactions happen and the water is not hot."),
            Part("(b)", "Describe the energy transfers that take place as the water flows down the pipe and through the turbine.", 2,
                M("Energy in the [[gravitational]] store of the water is transferred to the [[kinetic]] store of the water as it falls"),
                M("The moving water pushes the turbine round, so energy is transferred (mechanically) to the kinetic store of the [[turbine]]"),
                M("The turbine turns the [[generator]], which transfers the energy [[electrically]]")
            ).Lead("Any two from:"),
            Calc("(c)", "Calculate the gravitational potential energy lost by 1000 kg of water when it falls 80 m to the turbine.", 2, "J",
                M("Substitution: GPE = 1000 × 10 × 80", "you must recall GPE = m × g × h"),
                M("Evaluation: GPE = [[800 000 J]]", "allow 800 kJ or 8.0 × 10⁵ J; allow full credit for correct answer with no working")),
            Part("(d)", "Give one advantage and one disadvantage of generating electricity using hydroelectric power.", 2,
                M("Advantage: it is [[renewable]] / no carbon dioxide (greenhouse gas) is released when generating / it can be started up very quickly / no fuel costs / reliable", "one mark for any one advantage"),
                M("Disadvantage: building the dam [[floods]] a large area, destroying habitats or homes / very expensive to build / needs a suitable (hilly, rainy) location / output falls in a drought", "one mark for any one disadvantage")
            ).Lead("One mark for an advantage and one mark for a disadvantage:")
        ).Img("t4-hydro-dam").Lv(Easy),

        Q(1, "Which metal conducts best?",
            "A student investigates how well different materials conduct thermal energy.\n\nShe uses four rods of the same length and thickness, made of copper, aluminium, steel and glass. One end of each rod is in a trough of hot water. A drawing pin is stuck to each rod with wax, 20 cm from the trough. She times how long it takes for each pin to fall off.",
            Part("(a)", "State two variables the student should keep the same to make this a fair test.", 2,
                M("The [[length]] / diameter (thickness) of the rods", "rods are given as the same size – allow anyway"),
                M("The [[distance]] of each pin from the hot water"),
                M("The amount of wax used for each pin", "allow same size of drawing pin"),
                M("The temperature of the hot water", "allow the water is kept at a constant temperature"),
                M("The depth each rod goes into the water")
            ).Lead("Any two from:"),
            Part("(b)", "The table shows her results.\n\n<table><tr><th>material</th><th>time for pin to fall in s</th></tr><tr><td>copper</td><td>45</td></tr><tr><td>aluminium</td><td>80</td></tr><tr><td>steel</td><td>310</td></tr><tr><td>glass</td><td>pin had not fallen after 600 s</td></tr></table>\n\nPut the materials in order, from best conductor to worst conductor, and explain how the results show this.", 2,
                M("Order: copper, aluminium, steel, glass", "all four in the correct order for the mark"),
                M("The [[shorter the time]], the faster energy is conducted along the rod to melt the wax, so the better the conductor")),
            Part("(c)", "Explain how energy is transferred along a metal rod by conduction.", 3,
                M("Particles at the hot end gain energy and [[vibrate]] more", "allow gain kinetic energy"),
                M("They pass energy to neighbouring particles (by collisions / vibrations), so energy spreads along the rod"),
                M("Metals contain [[free electrons]] (delocalised electrons)"),
                M("The free electrons move through the metal and carry energy quickly to the cooler end", "do not accept 'heat particles' or 'heat rises'")
            ).Lead("Any three from:").Tip("Free electrons are why metals are much better conductors than non-metals such as glass."),
            Part("(d)", "Suggest two improvements to the student's experiment.", 2,
                M("[[Repeat]] the experiment and calculate a mean time for each rod"),
                M("Keep the water at a constant temperature, e.g. by heating it continuously / using a thermostatically controlled water bath"),
                M("Use temperature sensors (thermocouples) at the same point on each rod instead of wax and pins", "allow use a data logger"),
                M("Film the pins with a video camera / timer to time when each pin falls more precisely"),
                M("Heat all the rods at the same time so that they are in the same conditions", "allow shield the rods from draughts")
            ).Lead("Any two from:")
        ).Img("t4-conduction-rods").Lv(Medium),

        Q(1, "Convection in a beaker",
            "A student places a small crystal of potassium permanganate at the bottom of a beaker of cold water, against one side. The crystal dissolves slowly and colours the water purple.\n\nShe gently heats the beaker directly underneath the crystal, as shown in the diagram.",
            Part("(a)", "Describe what the student would see after heating the beaker for a few minutes.", 3,
                M("Purple colour [[rises]] from the crystal, above the flame"),
                M("The purple colour spreads [[across the top]] of the water"),
                M("It [[sinks]] down the opposite side of the beaker"),
                M("and moves back along the bottom, so the purple water goes round in a loop / circulates", "allow 'a convection current is seen' for this mark only")
            ).Lead("Any three from:"),
            Part("(b)", "Explain why the water moves in this way.", 3,
                M("Water near the flame is heated, so its particles move faster and further apart"),
                M("The heated water [[expands]] and becomes [[less dense]]", "do not accept 'the particles expand'"),
                M("so the warm water rises"),
                M("Cooler, [[denser]] water sinks to take its place, setting up a [[convection current]]")
            ).Lead("Any three from:").Tip("Do not say 'heat rises' – it is the less dense warm fluid that rises."),
            Part("(c)", "In a refrigerator, the cooling unit is placed at the top.\n\nExplain why this keeps all of the food in the refrigerator cold.", 2,
                M("Air next to the cooling unit is cooled, becomes [[denser]] and sinks"),
                M("Warmer air from lower down rises to the top to be cooled, so a [[convection current]] circulates air through the whole refrigerator"))
        ).Img("t4-convection-beaker").Lv(Medium),

        Q(1, "Kettle efficiency",
            "An electric kettle has a power of 2.0 kW. It takes 150 s to bring some water to the boil.",
            Calc("(a)", "Use the formula<br><strong>power = work done ÷ time taken</strong><br>to calculate the energy transferred to the kettle in 150 s.", 3, "J",
                M("Unit conversion: 2.0 kW = [[2000 W]]"),
                M("Rearrangement and substitution: energy = power × time = 2000 × 150"),
                M("Evaluation: energy = [[300 000 J]]", "allow 300 kJ or 3.0 × 10⁵ J; allow full credit for correct answer with no working")),
            Calc("(b)", "270 000 J of energy is transferred to the thermal store of the water.\n\nCalculate the efficiency of the kettle.", 2, "%",
                M("Substitution: efficiency = 270 000 ÷ 300 000 (× 100)", "you must recall the efficiency equation; ECF from (a)"),
                M("Evaluation: efficiency = [[90%]]", "allow 0.90; allow full credit for correct answer with no working")),
            Part("(c)", "Describe what happens to the rest of the energy supplied, and suggest how the design of the kettle reduces this wasted energy.", 3,
                M("The remaining 30 000 J is transferred to the [[thermal store]] of the kettle body / element", "do not accept 'lost' on its own"),
                M("and to the thermal store of the [[surroundings]] (air) by heating – the energy is dissipated", "allow some is transferred by sound"),
                M("The heating element is inside the water, so most energy goes straight into the water"),
                M("The body is made of plastic, which is a poor [[conductor]] (good insulator)", "allow the kettle has insulated / double walls"),
                M("A lid reduces energy transfer by convection and evaporation from the top")
            ).Lead("Any three from (for full marks you must say where the wasted energy goes and give at least one design feature):")
        ).Lv(Medium),

        Q(1, "Swinging pendulum",
            "A student releases a pendulum bob of mass 0.20 kg from position A. It swings through the lowest point B to position C.\n\nPosition A is 5.0 cm higher than position B.\n\nUse g = 10 N/kg.",
            Part("(a)", "Describe the energy transfers as the bob swings from A to B and then from B to C.", 2,
                M("From A to B, energy is transferred from the [[gravitational]] store to the [[kinetic]] store"),
                M("From B to C, energy is transferred from the kinetic store back to the gravitational store"),
                M("The kinetic store is largest (fastest speed) at B / the gravitational store is largest at A and C")
            ).Lead("Any two from:"),
            Calc("(b)", "Assume that no energy is dissipated.\n\nCalculate the speed of the bob at B.", 3, "m/s",
                M("GPE lost = 0.20 × 10 × 0.050 = [[0.10 J]]", "you must recall GPE = m × g × h; −1 if 5.0 cm is not converted to 0.050 m"),
                M("KE at B = 0.10 J, so 0.10 = ½ × 0.20 × v²", "you must recall KE = ½ × m × v²"),
                M("Evaluation: v² = 1.0, so v = [[1.0 m/s]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "A light gate shows that the actual speed of the bob at B is 0.90 m/s.\n\nCalculate the energy dissipated as the bob swings from A to B.", 2, "J",
                M("Actual KE = ½ × 0.20 × 0.90² = [[0.081 J]]"),
                M("Energy dissipated = 0.10 − 0.081 = [[0.019 J]]", "ECF from (b); allow 0.02 J")),
            Part("(d)", "The student notices that C is slightly lower than A.\n\nExplain why.", 2,
                M("Work is done against [[air resistance]] (and friction at the clamp)"),
                M("So some energy is transferred to the [[thermal]] store of the surroundings, and the bob has less energy in its gravitational store at C", "do not accept 'energy is lost' or 'used up' without saying where it goes")),
            Mcq("(e)", "The bob is replaced by one of mass 0.40 kg, released from the same height. No energy is dissipated.\n\nWhat is the speed of the new bob at B?",
                ["0.50 m/s", "0.71 m/s", "1.0 m/s", "2.0 m/s"], 'C',
                "m × g × h = ½ × m × v², so the mass cancels: v² = 2gh, which does not depend on mass. Doubling the mass doubles both the GPE and the KE needed, so the speed is still 1.0 m/s. A, B and D wrongly assume the speed depends on mass.")
        ).Img("t4-pendulum").Lv(Hard),

        Q(2, "Geothermal power station",
            "In some countries, such as Iceland and New Zealand, there are very hot rocks not far below the ground.\n\nThe diagram shows a geothermal power station. Cold water is pumped down to the hot rocks and returns to the surface as hot water and steam.",
            Part("(a)", "Describe the energy transfers involved in generating electricity in a geothermal power station.", 3,
                M("Energy in the [[thermal]] store of the hot rocks", "allow the rocks are heated by radioactive decay (nuclear store) inside the Earth"),
                M("is transferred by heating to the water, which turns to [[steam]]"),
                M("The steam turns a [[turbine]], transferring energy to its kinetic store"),
                M("The turbine turns a [[generator]], which transfers energy [[electrically]]")
            ).Lead("Any three from:"),
            Calc("(b)", "The power station has an electrical power output of 25 MW.\n\nCalculate the electrical energy it supplies in one day (24 hours).\n\nGive your answer in standard form.", 3, "J",
                M("Unit conversions: 25 MW = 25 000 000 W and 24 h = 24 × 3600 = [[86 400 s]]"),
                M("Substitution: energy = power × time = 25 000 000 × 86 400", "allow use of power = work done ÷ time taken"),
                M("Evaluation: energy = [[2.2 × 10¹² J]]", "allow 2.16 × 10¹² J; correct answer not in standard form scores 2 marks")),
            Calc("(c)", "The efficiency of the power station is 15%.\n\nCalculate the rate at which energy must be transferred from the hot rocks to the water (the total power input).", 2, "MW",
                M("Rearrangement and substitution: total power input = 25 ÷ 0.15", "allow efficiency = useful power output ÷ total power input"),
                M("Evaluation: total power input = [[170 MW]]", "allow 167 MW or 1.7 × 10⁸ W")),
            Part("(d)", "Explain why only a few countries generate electricity using geothermal power.", 2,
                M("Hot rocks are only found [[near the surface]] in a few places (volcanic areas / near plate boundaries)"),
                M("In other places the hot rocks are too deep, so drilling down to them would be too [[expensive]] / difficult"))
        ).Img("t4-geothermal").Lv(Hard),

        Q(1, "Insulating a house",
            "In winter, a house loses energy to the surroundings at an average rate of 5.0 kW while the heating is on.\n\nThe diagram shows the percentage of this energy that is transferred through each part of the house.",
            Calc("(a)", "Calculate the energy transferred through the roof in one day (24 hours).\n\nGive your answer in MJ.", 3, "MJ",
                M("Power through roof = 25% of 5000 W = [[1250 W]]"),
                M("Time = 24 × 3600 = 86 400 s, so energy = 1250 × 86 400 = 1.08 × 10⁸ J"),
                M("Evaluation: energy = [[108 MJ]]", "allow 110 MJ; answer of 1.08 × 10⁸ J (not in MJ) scores 2 marks")),
            Calc("(b)", "Cavity wall insulation would reduce the energy transferred through the walls by 60%.\n\nIt costs $1200 to install. Energy for heating costs $0.02 per MJ. The heating is on for 150 days each year.\n\nCalculate the payback time for the cavity wall insulation.", 4, "years",
                M("Power through walls = 35% of 5000 W = 1750 W, so power saved = 60% of 1750 = [[1050 W]]"),
                M("Energy saved each year = 1050 × 86 400 × 150 = 1.36 × 10¹⁰ J = [[13 600 MJ]]", "allow 13 608 MJ"),
                M("Money saved each year = 13 600 × 0.02 = [[$272]]", "allow $270–$273"),
                M("Payback time = 1200 ÷ 272 = [[4.4 years]]", "allow 4–4.5 years; ECF at each step")
            ).Tip("Payback time = cost of installing ÷ money saved each year."),
            Part("(c)", "The homeowner also fits loft insulation and double glazing.\n\nExplain how cavity wall insulation, loft insulation and double glazing each reduce the rate of energy transfer from the house.", 6,
                M("Cavity wall insulation fills the gap between the two walls with foam / fibres containing trapped air"),
                M("This stops air moving in the cavity, so [[convection]] currents cannot form in the cavity"),
                M("Air is a poor [[conductor]] (good insulator), so trapped air reduces conduction through the walls", "allow because the particles in a gas are far apart"),
                M("Loft insulation is a thick layer of fibres (e.g. mineral wool) on the loft floor that traps air"),
                M("This reduces conduction through the ceiling and stops convection currents carrying warm air into the loft"),
                M("Double glazing has two panes of glass with a thin layer of air (or a vacuum / argon) between them"),
                M("The gas layer reduces [[conduction]] through the window, and the gap is too narrow for large convection currents", "allow a vacuum stops conduction and convection"),
                M("Shiny / reflective foil (e.g. behind radiators or in the loft) reflects infrared [[radiation]] back into the house", "allow special coatings on double glazing reduce radiation")
            ).Lead("Any six from:").Tip("For each feature, name the method of energy transfer it reduces (conduction, convection or radiation) and say HOW.")
        ).Img("t4-house-heat-loss").Lv(VeryHard),

        Q(1, "Emergency stop",
            "A car of mass 1200 kg is travelling at 20 m/s. The driver brakes and the car comes to a stop.\n\nThe braking force is constant and is 8000 N.",
            Calc("(a)", "Calculate the kinetic energy of the car before it brakes.", 2, "J",
                M("Substitution: KE = ½ × 1200 × 20²", "you must recall KE = ½ × m × v²"),
                M("Evaluation: KE = [[240 000 J]]", "allow 240 kJ or 2.4 × 10⁵ J")),
            Calc("(b)", "Calculate the braking distance of the car.", 3, "m",
                M("Work done by the brakes = kinetic energy lost = [[240 000 J]]", "ECF from (a)"),
                M("Rearrangement: distance = work done ÷ force = 240 000 ÷ 8000", "you must recall work done = force × distance moved"),
                M("Evaluation: distance = [[30 m]]")),
            Part("(c)", "On a motorway the same car travels at 40 m/s.\n\nUsing ideas about energy, explain how the braking distance changes when the speed doubles. Assume the braking force is the same.", 3,
                M("Kinetic energy depends on [[speed squared]], so doubling the speed makes the KE [[four times]] bigger (960 000 J)"),
                M("The brakes must do four times as much work to stop the car"),
                M("With the same force, work done = force × distance, so the braking distance is four times bigger = [[120 m]]", "the number is needed for this mark; ECF from (b)")),
            Part("(d)", "After the emergency stop the brake discs are very hot.\n\nExplain what has happened to the energy of the car, and explain why the discs then cool down quickly at first and more slowly later.", 3,
                M("[[Friction]] between the brake pads and discs does work, transferring energy from the kinetic store to the [[thermal]] store of the brakes"),
                M("The energy is then dissipated to the surroundings by conduction, convection and radiation"),
                M("The hotter the discs, the [[faster]] they transfer energy, e.g. a hotter surface [[emits more]] infrared radiation", "allow larger temperature difference with the surroundings means faster energy transfer"),
                M("As the discs cool, the rate of energy transfer decreases, so they cool more slowly")
            ).Lead("Any three from (for full marks you must explain the change in cooling rate):")
        ).Lv(VeryHard),

        Q(2, "Pumped storage power station",
            "A pumped storage power station has two reservoirs. At night, when electricity is cheap, water is pumped up to the upper reservoir. When demand for electricity is high, the water flows back down through turbines to generate electricity.\n\nThe average height of the water in the upper reservoir is 500 m above the turbines.\n\nUse g = 10 N/kg.",
            Part("(a)", "Many wind farms supply the same electricity grid.\n\nExplain why a pumped storage power station is useful in this grid.", 2,
                M("It [[stores]] energy when supply is greater than demand, e.g. on windy nights"),
                M("It can start generating very [[quickly]] (in less than a minute) when demand rises suddenly or when the wind stops", "allow it makes up for the unreliable output of the wind turbines")),
            Calc("(b)", "The upper reservoir holds 6.0 × 10⁹ kg of water.\n\nCalculate the gravitational potential energy transferred when all of this water flows down to the turbines.", 2, "J",
                M("Substitution: GPE = 6.0 × 10⁹ × 10 × 500"),
                M("Evaluation: GPE = [[3.0 × 10¹³ J]]")),
            Calc("(c)", "When the upper reservoir empties, the station generates electricity at a power of 1.5 GW for 5.0 hours.\n\nCalculate the efficiency of the station when generating.", 3, "%",
                M("Unit conversions: 1.5 GW = 1.5 × 10⁹ W and 5.0 h = [[18 000 s]]"),
                M("Electrical energy = 1.5 × 10⁹ × 18 000 = [[2.7 × 10¹³ J]]"),
                M("Efficiency = 2.7 × 10¹³ ÷ 3.0 × 10¹³ = [[90%]]", "allow 0.90; ECF from (b)")),
            Calc("(d)", "Pumping the water up to the upper reservoir has an efficiency of 80%.\n\nCalculate the overall efficiency of storing and then returning electrical energy.", 3, "%",
                M("Electrical energy needed to pump the water up = 3.0 × 10¹³ ÷ 0.80"),
                M("= [[3.75 × 10¹³ J]]"),
                M("Overall efficiency = 2.7 × 10¹³ ÷ 3.75 × 10¹³ = [[72%]]", "allow 0.72; allow 0.90 × 0.80 = 72% for full marks; ECF from (b) and (c)")
            ).Tip("When two transfers happen one after the other, the overall efficiency is the two efficiencies multiplied together.")
        ).Lv(VeryHard),
    ];
}
