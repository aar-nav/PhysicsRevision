using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhysicsRevision.Data;

/// <summary>Key/value store for app housekeeping, e.g. the seed content version.</summary>
public class AppMeta
{
    [Key, MaxLength(50)] public string Key { get; set; } = "";
    [MaxLength(200)] public string Value { get; set; } = "";
}

/// <summary>One of the eight main topics in the Edexcel International GCSE Physics (4PH1) specification.</summary>
public class Topic
{
    public int Id { get; set; }
    public int Number { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(100)] public string Slug { get; set; } = "";
    [MaxLength(400)] public string Summary { get; set; } = "";
    /// <summary>Sub-topic headings from the specification, e.g. "Movement and position".</summary>
    public List<string> SubTopics { get; set; } = [];

    public List<Equation> Equations { get; set; } = [];
    public List<Definition> Definitions { get; set; } = [];
    public List<Question> Questions { get; set; } = [];
}

/// <summary>A relationship students must "know and use" (recall) or "use" (given on the formula sheet).</summary>
public class Equation
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
    [MaxLength(10)] public string SpecRef { get; set; } = "";
    [MaxLength(100)] public string Name { get; set; } = "";
    /// <summary>Word equation, e.g. "wave speed = frequency × wavelength".</summary>
    [MaxLength(300)] public string WordEquation { get; set; } = "";
    /// <summary>Symbol equation; may contain &lt;sup&gt;/&lt;sub&gt; markup.</summary>
    [MaxLength(300)] public string SymbolEquation { get; set; } = "";
    /// <summary>True for "know and use" (must be memorised); false if printed on the exam formula sheet.</summary>
    public bool MustRecall { get; set; }
    /// <summary>Physics-only (P) content – assessed on Paper 2 only.</summary>
    public bool PhysicsOnly { get; set; }
    public List<EquationVariable> Variables { get; set; } = [];
    public int SortOrder { get; set; }
}

public class EquationVariable
{
    public string Symbol { get; set; } = "";
    public string Quantity { get; set; } = "";
    public string Unit { get; set; } = "";
}

/// <summary>A key term students must be able to define. Key phrases are marked in <see cref="Text"/> with [[double brackets]].</summary>
public class Definition
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
    [MaxLength(10)] public string SpecRef { get; set; } = "";
    [MaxLength(100)] public string Term { get; set; } = "";
    [MaxLength(600)] public string Text { get; set; } = "";
    public bool PhysicsOnly { get; set; }
    public int SortOrder { get; set; }
}

public class QuestionImage
{
    public int Id { get; set; }
    /// <summary>Stable key used by the seed data, e.g. "velocity-time-train".</summary>
    [MaxLength(100)] public string Key { get; set; } = "";
    [MaxLength(50)] public string ContentType { get; set; } = "image/svg+xml";
    public byte[] Data { get; set; } = [];
    [MaxLength(300)] public string AltText { get; set; } = "";
}

/// <summary>How demanding a question is, roughly mapped to 9–1 grades.</summary>
public enum Difficulty
{
    Easy = 1,      // grades 3–4: recall, single-step, equation given
    Medium = 2,    // grades 5–6: standard exam questions
    Hard = 3,      // grades 7–8: multi-step, analysis, extended answers
    VeryHard = 4,  // grade 9: unfamiliar contexts, synoptic, evaluation
}

public enum PartKind
{
    Written = 0,
    MultipleChoice = 1,
    Calculation = 2,
}

/// <summary>An exam-style question made up of lettered parts.</summary>
public class Question
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
    /// <summary>1 = Paper 1 (Double/Single award content), 2 = Paper 2 (includes Physics-only content).</summary>
    public int Paper { get; set; }
    public Difficulty Difficulty { get; set; }
    [MaxLength(150)] public string Title { get; set; } = "";
    /// <summary>Opening stem of the question (light HTML allowed).</summary>
    public string Intro { get; set; } = "";
    public int? ImageId { get; set; }
    public QuestionImage? Image { get; set; }
    public int SortOrder { get; set; }
    public List<QuestionPart> Parts { get; set; } = [];

    [NotMapped] public int TotalMarks => Parts.Sum(p => p.Marks);
    /// <summary>Seed-time only: key of the image to attach.</summary>
    [NotMapped] public string? ImageKey { get; set; }
}

public class QuestionPart
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    /// <summary>Part label as printed, e.g. "(a)", "(b)(ii)".</summary>
    [MaxLength(20)] public string Label { get; set; } = "";
    public string Prompt { get; set; } = "";
    public int Marks { get; set; }
    public PartKind Kind { get; set; }
    /// <summary>For multiple choice: the four options (without the letter).</summary>
    public List<string> Options { get; set; } = [];
    /// <summary>For multiple choice: "A"–"D".</summary>
    [MaxLength(1)] public string? CorrectOption { get; set; }
    /// <summary>For calculations: unit printed after the answer line (blank if the unit mark is the student's job).</summary>
    [MaxLength(30)] public string? AnswerUnit { get; set; }
    /// <summary>Lead-in line for the mark scheme, e.g. "Any two from:".</summary>
    [MaxLength(100)] public string? SchemeLead { get; set; }
    /// <summary>Optional examiner tip shown with the mark scheme.</summary>
    public string? Guidance { get; set; }
    public int? ImageId { get; set; }
    public QuestionImage? Image { get; set; }
    public int SortOrder { get; set; }
    public List<MarkPoint> MarkPoints { get; set; } = [];

    [NotMapped] public string? ImageKey { get; set; }
}

/// <summary>One creditworthy point in the mark scheme. Required words are marked with [[double brackets]].</summary>
public class MarkPoint
{
    public int Id { get; set; }
    public int QuestionPartId { get; set; }
    public QuestionPart QuestionPart { get; set; } = null!;
    public string Text { get; set; } = "";
    /// <summary>Examiner notes: what to allow / ignore / reject.</summary>
    public string? Notes { get; set; }
    public int Marks { get; set; } = 1;
    public int SortOrder { get; set; }
}
