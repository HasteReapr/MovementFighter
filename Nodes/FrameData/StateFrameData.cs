using Godot;

namespace Scripts.Nodes.FrameData
{
    [Tool, GlobalClass]
    internal partial class StateFrameData : Area2D
    {
        [ExportToolButton("Click Me!", Icon = "ControlAlignFullRect")]
        public Callable createHitbox => Callable.From(CreateHitbox);
        
        [Export]
        public Node associated_state;

        

        public override void _EnterTree()
        {

        }

        public override void _Ready()
        {
            if (Engine.IsEditorHint())
            {
                CollisionLayer = 4 | 8;
                CollisionMask = 4 | 8;

                UpdateConfigurationWarnings();
            }
        }

        private void CreateHitbox()
        {
            GD.Print("Creating a new hitbox");

            Hitbox hitbox = new Hitbox();
            hitbox.damage_info = new DamageInfo()
            {
                damage = 10,
            };

            hitbox.CollisionLayer = CollisionLayer;
            hitbox.CollisionMask = CollisionMask;

            Area2D hitboxCollision = new Area2D();

            hitbox.AddChild(hitboxCollision);

            AddChild(hitbox);
        }

        public override string[] _GetConfigurationWarnings()
        {
            string[] warnings = new string[4];
            if(associated_state == null)
                warnings[0] = "Please assign an associate state.";

            return base._GetConfigurationWarnings();
        }
    }
}
