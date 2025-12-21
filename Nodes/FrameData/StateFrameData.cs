using Godot;
using Godot.NativeInterop;
using System.Collections.Generic;
using System.Linq;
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
        
        [ExportToolButton("Create Frame Info", Icon = "CryptoKey")]
        public Callable createFrameInfo => Callable.From(CreateFrameDataOnThisFrame);
        
        [ExportToolButton("Clear Frame Data", Icon = "Remove")]
        public Callable clearFrameData => Callable.From(ClearFrameData);
        
        [Export]
        public Node player;
        [Export]
        public AnimationPlayer animation_player;

        public Dictionary<int, FrameData> frameData;

        private uint CollisionLayer = 4 | 8;

        public override void _Ready()
        {
            if (Engine.IsEditorHint())
            {
                if(frameData == null)
                {
                    GD.Print("The frame data is null! Creating new frame data...");
                    frameData = new Dictionary<int, FrameData>();
                }
                UpdateConfigurationWarnings();
            }
        }

        private void CreateFrameDataOnThisFrame()
        {
            int currentFrame = (int)(animation_player.CurrentAnimationPosition * 10);

            if (!frameData.ContainsKey(currentFrame))
            {
                // If the current dictionary value is null we set up things, if not then we just ignore this.
                GD.Print($"Creating data for this frame {currentFrame}!");
                FrameData data = new FrameData();

                frameData.Add(currentFrame, data);
            }
            else
            {
                GD.Print($"There's already data for this frame : {currentFrame}!");
            }
        }

        private void CreateHitbox()
        {
            int currentFrame = (int)(animation_player.CurrentAnimationPosition * 10);
            if (!frameData.ContainsKey(currentFrame))
            {
                GD.Print($"You need to create data for this frame [{currentFrame}] first!");
                return;
            }
            //If we have a hitbnox in this frame already, we break out to avoid making mulitple hitboxes per frame.
            else if (frameData[currentFrame].hitbox != null)
            {
                GD.Print($"There is already a hitbox for this frame : {currentFrame}!");
                return;
            }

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
            
            CollisionPolygon2D hitboxCollision = new CollisionPolygon2D();
            hitboxCollision.Name = "Hitbox Shape";
            float size = 8.0f;
            Vector2[] shape = [new Vector2(-size, -size), new Vector2(-size, size), new Vector2(size, size), new Vector2(size, -size)];
            hitboxCollision.Polygon = shape;
        
            hitbox.AddChild(hitboxCollision);

            AddChild(hitbox);
            
            hitbox.Owner = GetTree().EditedSceneRoot;
            hitboxCollision.Owner = GetTree().EditedSceneRoot;

            frameData[currentFrame].hitbox = hitbox;
        }
        
        private void CreateHurtbox()
        {
            int currentFrame = (int)(animation_player.CurrentAnimationPosition * 10);
            if (!frameData.ContainsKey(currentFrame))
            {
                GD.Print($"You need to create data for this frame [{currentFrame}] first!");
                return;
            }
            //If we have a hurtbox in this frame already, we break out to avoid making mulitple hitboxes per frame.
            else if (frameData[currentFrame].hurtbox != null)
            {
                GD.Print($"There is already a hurtbox for this frame : {currentFrame}!");
                return;
            }

            GD.Print("Creating a new hurtbox");
            //This is for setting up the undo/redo to be able to quickly undo adding a hitbox.
            //var undo_redo = EditorInterface.Singleton.GetEditorUndoRedo();
            //undo_redo.CreateAction("Create hitbox.");

            Hurtbox hurtbox = new Hurtbox();
            hurtbox.Name = "New Hurtbox";

            hurtbox.CollisionLayer = CollisionLayer;
            hurtbox.CollisionMask = CollisionLayer;


            CollisionPolygon2D hurtboxCollision = new CollisionPolygon2D();
            hurtboxCollision.Name = "Hitbox Shape";
            float size = 8.0f;
            Vector2[] shape = [new Vector2(-size, -size), new Vector2(-size, size), new Vector2(size, size), new Vector2(size, -size)];
            hurtboxCollision.Polygon = shape;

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
        public Hitbox hitbox = null;
        public Hurtbox hurtbox = null;
    }
}