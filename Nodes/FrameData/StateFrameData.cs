using Godot;
using Godot.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security;

namespace Scripts.Nodes.FrameData
{
    [Tool, GlobalClass]
    internal partial class StateFrameData : Node
    {
        /// <summary>
        /// This is a class that holds frame data for one specific state. For something like the Idle state, or a specific attack state.
        /// It holds a list of FrameData objects, these objects are just holders for Hitboxes and Hurtboxes of the specific frame.
        /// </summary>
        
        [ExportToolButton("Create Hitbox", Icon = "Skeleton3D")]
        public Callable createHitbox => Callable.From(CreateHitbox);

        [ExportToolButton("Create Hurtbox", Icon = "Skeleton2D")]
        public Callable createHurtbox => Callable.From(CreateHurtbox);
        
        [ExportToolButton("Clear Frame Data", Icon = "Remove")]
        public Callable clearFrameData => Callable.From(ClearFrameData);
        
        [Export]
        public Node player;
        [Export]
        public AnimationPlayer animation_player;

        public List<FrameData> frameData;

        private uint CollisionLayer = 4 | 8;

        public override void _Ready()
        {
            frameData = new List<FrameData>();

            if (Engine.IsEditorHint())
            {

                UpdateConfigurationWarnings();
            }
        }

        private void CreateHitbox()
        {
            GD.Print("Creating a new hitbox");
            //This is for setting up the undo/redo to be able to quickly undo adding a hitbox.
            //var undo_redo = EditorInterface.Singleton.GetEditorUndoRedo();
            //undo_redo.CreateAction("Create hitbox.");

            Hitbox hitbox = new Hitbox();
            hitbox.Name = "New Hitbox";
            hitbox.damage_info = new DamageInfo()
            {
                damage = 10,
            };

            hitbox.CollisionLayer = CollisionLayer;
            hitbox.CollisionMask = CollisionLayer;
            
            CollisionShape2D hitboxCollision = new CollisionShape2D();
            hitboxCollision.Name = "HBC";
            hitboxCollision.Shape = new CapsuleShape2D();
            hitboxCollision.DebugColor = new Color(1, 0, 0, 0.5f);
            hitboxCollision.Rotation = Mathf.DegToRad(90);
        
            hitbox.AddChild(hitboxCollision);

            AddChild(hitbox);
            
            hitbox.Owner = GetTree().EditedSceneRoot;
            hitboxCollision.Owner = GetTree().EditedSceneRoot;
            
            int currentFrame = (int)(animation_player.CurrentAnimationPosition * 10);
            GD.Print($"On frame {currentFrame}");

            //If the frame we are trying to put information into is null, we create the frame, otherwise we just insert the data.
            if (frameData.ElementAt(currentFrame) == null)
            {
                frameData[currentFrame] = new FrameData();
                frameData[currentFrame].hitboxes = new List<Hitbox>();
                frameData[currentFrame].hurtboxes = new List<Hurtbox>();
            }
            else
            {
                frameData[currentFrame].hitboxes.Add(hitbox);
            }
        }
        
        private void CreateHurtbox()
        {
            GD.Print("Creating a new hurtbox");
            //This is for setting up the undo/redo to be able to quickly undo adding a hitbox.
            //var undo_redo = EditorInterface.Singleton.GetEditorUndoRedo();
            //undo_redo.CreateAction("Create hitbox.");

            Hurtbox hurtbox = new Hurtbox();
            hurtbox.Name = "New Hurtbox";

            hurtbox.CollisionLayer = CollisionLayer;
            hurtbox.CollisionMask = CollisionLayer;
            

            CollisionShape2D hurtboxCollision = new CollisionShape2D();
            hurtboxCollision.Name = "HBC";
            hurtboxCollision.Shape = new CapsuleShape2D();
            hurtboxCollision.DebugColor = new Color(0, 0.598f, 0.59f, 0.5f);
            hurtboxCollision.Rotation = Mathf.DegToRad(90);

            hurtbox.AddChild(hurtboxCollision);

            AddChild(hurtbox);
            
            hurtbox.Owner = GetTree().EditedSceneRoot;
            hurtboxCollision.Owner = GetTree().EditedSceneRoot;
        }

        //This method is used in the case I want to fully reset all frame data. It deletes the entire list of frame data, and deletes all hitboxes.
        private void ClearFrameData()
        {
            foreach(var child in GetChildren())
            {
                child.Dispose();
            }

            frameData.Clear();
        }

        public override string[] _GetConfigurationWarnings()
        {
            string[] warnings = new string[4];
            if(animation_player == null)
                warnings[0] = "Please assign an associate state.";

            return base._GetConfigurationWarnings();
        }
    }

    internal class FrameData
    {
        public List<Hitbox> hitboxes;
        public List<Hurtbox> hurtboxes;
        public int frame;
    }
}