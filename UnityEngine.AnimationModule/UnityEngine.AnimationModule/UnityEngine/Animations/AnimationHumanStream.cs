using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x020000F9 RID: 249
	[StructLayout(2)]
	public struct AnimationHumanStream
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x00009448 File Offset: 0x00007648
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationHumanStream()
		{
			Il2CppClassPointerStore<AnimationHumanStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationHumanStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationHumanStream>.NativeClassPtr);
			AnimationHumanStream.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationHumanStream>.NativeClassPtr, "stream");
			AnimationHumanStream.GetHumanScale_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.GetHumanScale_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::GetHumanScale_Injected");
			AnimationHumanStream.GetFootHeight_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.GetFootHeight_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::GetFootHeight_Injected");
			AnimationHumanStream.InternalResetToStancePose_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalResetToStancePose_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalResetToStancePose_Injected");
			AnimationHumanStream.InternalGetGoalPositionFromPose_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalPositionFromPose_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalPositionFromPose_Injected");
			AnimationHumanStream.InternalGetGoalRotationFromPose_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalRotationFromPose_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalRotationFromPose_Injected");
			AnimationHumanStream.InternalGetBodyLocalPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetBodyLocalPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetBodyLocalPosition_Injected");
			AnimationHumanStream.InternalSetBodyLocalPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetBodyLocalPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetBodyLocalPosition_Injected");
			AnimationHumanStream.InternalGetBodyLocalRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetBodyLocalRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetBodyLocalRotation_Injected");
			AnimationHumanStream.InternalSetBodyLocalRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetBodyLocalRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetBodyLocalRotation_Injected");
			AnimationHumanStream.InternalGetBodyPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetBodyPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetBodyPosition_Injected");
			AnimationHumanStream.InternalSetBodyPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetBodyPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetBodyPosition_Injected");
			AnimationHumanStream.InternalGetBodyRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetBodyRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetBodyRotation_Injected");
			AnimationHumanStream.InternalSetBodyRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetBodyRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetBodyRotation_Injected");
			AnimationHumanStream.InternalGetMuscle_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetMuscle_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetMuscle_Injected");
			AnimationHumanStream.InternalSetMuscle_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetMuscle_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetMuscle_Injected");
			AnimationHumanStream.GetLeftFootVelocity_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.GetLeftFootVelocity_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::GetLeftFootVelocity_Injected");
			AnimationHumanStream.GetRightFootVelocity_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.GetRightFootVelocity_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::GetRightFootVelocity_Injected");
			AnimationHumanStream.InternalGetGoalLocalPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalLocalPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalLocalPosition_Injected");
			AnimationHumanStream.InternalSetGoalLocalPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetGoalLocalPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetGoalLocalPosition_Injected");
			AnimationHumanStream.InternalGetGoalLocalRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalLocalRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalLocalRotation_Injected");
			AnimationHumanStream.InternalSetGoalLocalRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetGoalLocalRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetGoalLocalRotation_Injected");
			AnimationHumanStream.InternalGetGoalPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalPosition_Injected");
			AnimationHumanStream.InternalSetGoalPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetGoalPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetGoalPosition_Injected");
			AnimationHumanStream.InternalGetGoalRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalRotation_Injected");
			AnimationHumanStream.InternalSetGoalRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetGoalRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetGoalRotation_Injected");
			AnimationHumanStream.InternalSetGoalWeightPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetGoalWeightPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetGoalWeightPosition_Injected");
			AnimationHumanStream.InternalSetGoalWeightRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetGoalWeightRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetGoalWeightRotation_Injected");
			AnimationHumanStream.InternalGetGoalWeightPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalWeightPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalWeightPosition_Injected");
			AnimationHumanStream.InternalGetGoalWeightRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetGoalWeightRotation_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetGoalWeightRotation_Injected");
			AnimationHumanStream.InternalGetHintPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetHintPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetHintPosition_Injected");
			AnimationHumanStream.InternalSetHintPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetHintPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetHintPosition_Injected");
			AnimationHumanStream.InternalSetHintWeightPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetHintWeightPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetHintWeightPosition_Injected");
			AnimationHumanStream.InternalGetHintWeightPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalGetHintWeightPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalGetHintWeightPosition_Injected");
			AnimationHumanStream.InternalSetLookAtPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetLookAtPosition_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetLookAtPosition_Injected");
			AnimationHumanStream.InternalSetLookAtClampWeight_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetLookAtClampWeight_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetLookAtClampWeight_Injected");
			AnimationHumanStream.InternalSetLookAtBodyWeight_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetLookAtBodyWeight_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetLookAtBodyWeight_Injected");
			AnimationHumanStream.InternalSetLookAtHeadWeight_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetLookAtHeadWeight_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetLookAtHeadWeight_Injected");
			AnimationHumanStream.InternalSetLookAtEyesWeight_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSetLookAtEyesWeight_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSetLookAtEyesWeight_Injected");
			AnimationHumanStream.InternalSolveIK_InjectedDelegateField = IL2CPP.ResolveICall<AnimationHumanStream.InternalSolveIK_InjectedDelegate>("UnityEngine.Animations.AnimationHumanStream::InternalSolveIK_Injected");
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000096D5 File Offset: 0x000078D5
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationHumanStream>.NativeClassPtr, ref this));
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x000096E8 File Offset: 0x000078E8
		public bool isValid
		{
			get
			{
				return this.stream != IntPtr.Zero;
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000970C File Offset: 0x0000790C
		public void ThrowIfInvalid()
		{
			bool flag = !this.isValid;
			if (flag)
			{
				throw new InvalidOperationException("The AnimationHumanStream is invalid.");
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00009734 File Offset: 0x00007934
		public float humanScale
		{
			get
			{
				this.ThrowIfInvalid();
				return this.GetHumanScale();
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00009754 File Offset: 0x00007954
		public float leftFootHeight
		{
			get
			{
				this.ThrowIfInvalid();
				return this.GetFootHeight(true);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00009774 File Offset: 0x00007974
		public float rightFootHeight
		{
			get
			{
				this.ThrowIfInvalid();
				return this.GetFootHeight(false);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00009794 File Offset: 0x00007994
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x000097B3 File Offset: 0x000079B3
		public Vector3 bodyLocalPosition
		{
			get
			{
				this.ThrowIfInvalid();
				return this.InternalGetBodyLocalPosition();
			}
			set
			{
				this.ThrowIfInvalid();
				this.InternalSetBodyLocalPosition(value);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x000097C8 File Offset: 0x000079C8
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x000097E7 File Offset: 0x000079E7
		public Quaternion bodyLocalRotation
		{
			get
			{
				this.ThrowIfInvalid();
				return this.InternalGetBodyLocalRotation();
			}
			set
			{
				this.ThrowIfInvalid();
				this.InternalSetBodyLocalRotation(value);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000097FC File Offset: 0x000079FC
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000981B File Offset: 0x00007A1B
		public Vector3 bodyPosition
		{
			get
			{
				this.ThrowIfInvalid();
				return this.InternalGetBodyPosition();
			}
			set
			{
				this.ThrowIfInvalid();
				this.InternalSetBodyPosition(value);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00009830 File Offset: 0x00007A30
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000984F File Offset: 0x00007A4F
		public Quaternion bodyRotation
		{
			get
			{
				this.ThrowIfInvalid();
				return this.InternalGetBodyRotation();
			}
			set
			{
				this.ThrowIfInvalid();
				this.InternalSetBodyRotation(value);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00009864 File Offset: 0x00007A64
		public float GetMuscle(MuscleHandle muscle)
		{
			this.ThrowIfInvalid();
			return this.InternalGetMuscle(muscle);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00009884 File Offset: 0x00007A84
		public void SetMuscle(MuscleHandle muscle, float value)
		{
			this.ThrowIfInvalid();
			this.InternalSetMuscle(muscle, value);
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00009898 File Offset: 0x00007A98
		public Vector3 leftFootVelocity
		{
			get
			{
				this.ThrowIfInvalid();
				return this.GetLeftFootVelocity();
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x000098B8 File Offset: 0x00007AB8
		public Vector3 rightFootVelocity
		{
			get
			{
				this.ThrowIfInvalid();
				return this.GetRightFootVelocity();
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000098D7 File Offset: 0x00007AD7
		public void ResetToStancePose()
		{
			this.ThrowIfInvalid();
			this.InternalResetToStancePose();
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000098E8 File Offset: 0x00007AE8
		public Vector3 GetGoalPositionFromPose(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalPositionFromPose(index);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00009908 File Offset: 0x00007B08
		public Quaternion GetGoalRotationFromPose(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalRotationFromPose(index);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00009928 File Offset: 0x00007B28
		public Vector3 GetGoalLocalPosition(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalLocalPosition(index);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00009948 File Offset: 0x00007B48
		public void SetGoalLocalPosition(AvatarIKGoal index, Vector3 pos)
		{
			this.ThrowIfInvalid();
			this.InternalSetGoalLocalPosition(index, pos);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000995C File Offset: 0x00007B5C
		public Quaternion GetGoalLocalRotation(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalLocalRotation(index);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0000997C File Offset: 0x00007B7C
		public void SetGoalLocalRotation(AvatarIKGoal index, Quaternion rot)
		{
			this.ThrowIfInvalid();
			this.InternalSetGoalLocalRotation(index, rot);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00009990 File Offset: 0x00007B90
		public Vector3 GetGoalPosition(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalPosition(index);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000099B0 File Offset: 0x00007BB0
		public void SetGoalPosition(AvatarIKGoal index, Vector3 pos)
		{
			this.ThrowIfInvalid();
			this.InternalSetGoalPosition(index, pos);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000099C4 File Offset: 0x00007BC4
		public Quaternion GetGoalRotation(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalRotation(index);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x000099E4 File Offset: 0x00007BE4
		public void SetGoalRotation(AvatarIKGoal index, Quaternion rot)
		{
			this.ThrowIfInvalid();
			this.InternalSetGoalRotation(index, rot);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x000099F7 File Offset: 0x00007BF7
		public void SetGoalWeightPosition(AvatarIKGoal index, float value)
		{
			this.ThrowIfInvalid();
			this.InternalSetGoalWeightPosition(index, value);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00009A0A File Offset: 0x00007C0A
		public void SetGoalWeightRotation(AvatarIKGoal index, float value)
		{
			this.ThrowIfInvalid();
			this.InternalSetGoalWeightRotation(index, value);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00009A20 File Offset: 0x00007C20
		public float GetGoalWeightPosition(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalWeightPosition(index);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00009A40 File Offset: 0x00007C40
		public float GetGoalWeightRotation(AvatarIKGoal index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetGoalWeightRotation(index);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00009A60 File Offset: 0x00007C60
		public Vector3 GetHintPosition(AvatarIKHint index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetHintPosition(index);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00009A80 File Offset: 0x00007C80
		public void SetHintPosition(AvatarIKHint index, Vector3 pos)
		{
			this.ThrowIfInvalid();
			this.InternalSetHintPosition(index, pos);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00009A93 File Offset: 0x00007C93
		public void SetHintWeightPosition(AvatarIKHint index, float value)
		{
			this.ThrowIfInvalid();
			this.InternalSetHintWeightPosition(index, value);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00009AA8 File Offset: 0x00007CA8
		public float GetHintWeightPosition(AvatarIKHint index)
		{
			this.ThrowIfInvalid();
			return this.InternalGetHintWeightPosition(index);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00009AC8 File Offset: 0x00007CC8
		public void SetLookAtPosition(Vector3 lookAtPosition)
		{
			this.ThrowIfInvalid();
			this.InternalSetLookAtPosition(lookAtPosition);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00009ADA File Offset: 0x00007CDA
		public void SetLookAtClampWeight(float weight)
		{
			this.ThrowIfInvalid();
			this.InternalSetLookAtClampWeight(weight);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00009AEC File Offset: 0x00007CEC
		public void SetLookAtBodyWeight(float weight)
		{
			this.ThrowIfInvalid();
			this.InternalSetLookAtBodyWeight(weight);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00009AFE File Offset: 0x00007CFE
		public void SetLookAtHeadWeight(float weight)
		{
			this.ThrowIfInvalid();
			this.InternalSetLookAtHeadWeight(weight);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00009B10 File Offset: 0x00007D10
		public void SetLookAtEyesWeight(float weight)
		{
			this.ThrowIfInvalid();
			this.InternalSetLookAtEyesWeight(weight);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00009B22 File Offset: 0x00007D22
		public void SolveIK()
		{
			this.ThrowIfInvalid();
			this.InternalSolveIK();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00009B33 File Offset: 0x00007D33
		public float GetHumanScale()
		{
			return AnimationHumanStream.GetHumanScale_Injected(ref this);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00009B3B File Offset: 0x00007D3B
		public float GetFootHeight(bool left)
		{
			return AnimationHumanStream.GetFootHeight_Injected(ref this, left);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00009B44 File Offset: 0x00007D44
		public void InternalResetToStancePose()
		{
			AnimationHumanStream.InternalResetToStancePose_Injected(ref this);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00009B4C File Offset: 0x00007D4C
		public Vector3 InternalGetGoalPositionFromPose(AvatarIKGoal index)
		{
			Vector3 vector;
			AnimationHumanStream.InternalGetGoalPositionFromPose_Injected(ref this, index, out vector);
			return vector;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00009B64 File Offset: 0x00007D64
		public Quaternion InternalGetGoalRotationFromPose(AvatarIKGoal index)
		{
			Quaternion quaternion;
			AnimationHumanStream.InternalGetGoalRotationFromPose_Injected(ref this, index, out quaternion);
			return quaternion;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00009B7C File Offset: 0x00007D7C
		public Vector3 InternalGetBodyLocalPosition()
		{
			Vector3 vector;
			AnimationHumanStream.InternalGetBodyLocalPosition_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00009B92 File Offset: 0x00007D92
		public void InternalSetBodyLocalPosition(Vector3 value)
		{
			AnimationHumanStream.InternalSetBodyLocalPosition_Injected(ref this, ref value);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00009B9C File Offset: 0x00007D9C
		public Quaternion InternalGetBodyLocalRotation()
		{
			Quaternion quaternion;
			AnimationHumanStream.InternalGetBodyLocalRotation_Injected(ref this, out quaternion);
			return quaternion;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00009BB2 File Offset: 0x00007DB2
		public void InternalSetBodyLocalRotation(Quaternion value)
		{
			AnimationHumanStream.InternalSetBodyLocalRotation_Injected(ref this, ref value);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00009BBC File Offset: 0x00007DBC
		public Vector3 InternalGetBodyPosition()
		{
			Vector3 vector;
			AnimationHumanStream.InternalGetBodyPosition_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00009BD2 File Offset: 0x00007DD2
		public void InternalSetBodyPosition(Vector3 value)
		{
			AnimationHumanStream.InternalSetBodyPosition_Injected(ref this, ref value);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00009BDC File Offset: 0x00007DDC
		public Quaternion InternalGetBodyRotation()
		{
			Quaternion quaternion;
			AnimationHumanStream.InternalGetBodyRotation_Injected(ref this, out quaternion);
			return quaternion;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00009BF2 File Offset: 0x00007DF2
		public void InternalSetBodyRotation(Quaternion value)
		{
			AnimationHumanStream.InternalSetBodyRotation_Injected(ref this, ref value);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00009BFC File Offset: 0x00007DFC
		public float InternalGetMuscle(MuscleHandle muscle)
		{
			return AnimationHumanStream.InternalGetMuscle_Injected(ref this, ref muscle);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00009C06 File Offset: 0x00007E06
		public void InternalSetMuscle(MuscleHandle muscle, float value)
		{
			AnimationHumanStream.InternalSetMuscle_Injected(ref this, ref muscle, value);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00009C14 File Offset: 0x00007E14
		public Vector3 GetLeftFootVelocity()
		{
			Vector3 vector;
			AnimationHumanStream.GetLeftFootVelocity_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00009C2C File Offset: 0x00007E2C
		public Vector3 GetRightFootVelocity()
		{
			Vector3 vector;
			AnimationHumanStream.GetRightFootVelocity_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00009C44 File Offset: 0x00007E44
		public Vector3 InternalGetGoalLocalPosition(AvatarIKGoal index)
		{
			Vector3 vector;
			AnimationHumanStream.InternalGetGoalLocalPosition_Injected(ref this, index, out vector);
			return vector;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00009C5B File Offset: 0x00007E5B
		public void InternalSetGoalLocalPosition(AvatarIKGoal index, Vector3 pos)
		{
			AnimationHumanStream.InternalSetGoalLocalPosition_Injected(ref this, index, ref pos);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00009C68 File Offset: 0x00007E68
		public Quaternion InternalGetGoalLocalRotation(AvatarIKGoal index)
		{
			Quaternion quaternion;
			AnimationHumanStream.InternalGetGoalLocalRotation_Injected(ref this, index, out quaternion);
			return quaternion;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00009C7F File Offset: 0x00007E7F
		public void InternalSetGoalLocalRotation(AvatarIKGoal index, Quaternion rot)
		{
			AnimationHumanStream.InternalSetGoalLocalRotation_Injected(ref this, index, ref rot);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00009C8C File Offset: 0x00007E8C
		public Vector3 InternalGetGoalPosition(AvatarIKGoal index)
		{
			Vector3 vector;
			AnimationHumanStream.InternalGetGoalPosition_Injected(ref this, index, out vector);
			return vector;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00009CA3 File Offset: 0x00007EA3
		public void InternalSetGoalPosition(AvatarIKGoal index, Vector3 pos)
		{
			AnimationHumanStream.InternalSetGoalPosition_Injected(ref this, index, ref pos);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00009CB0 File Offset: 0x00007EB0
		public Quaternion InternalGetGoalRotation(AvatarIKGoal index)
		{
			Quaternion quaternion;
			AnimationHumanStream.InternalGetGoalRotation_Injected(ref this, index, out quaternion);
			return quaternion;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00009CC7 File Offset: 0x00007EC7
		public void InternalSetGoalRotation(AvatarIKGoal index, Quaternion rot)
		{
			AnimationHumanStream.InternalSetGoalRotation_Injected(ref this, index, ref rot);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00009CD2 File Offset: 0x00007ED2
		public void InternalSetGoalWeightPosition(AvatarIKGoal index, float value)
		{
			AnimationHumanStream.InternalSetGoalWeightPosition_Injected(ref this, index, value);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00009CDC File Offset: 0x00007EDC
		public void InternalSetGoalWeightRotation(AvatarIKGoal index, float value)
		{
			AnimationHumanStream.InternalSetGoalWeightRotation_Injected(ref this, index, value);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00009CE6 File Offset: 0x00007EE6
		public float InternalGetGoalWeightPosition(AvatarIKGoal index)
		{
			return AnimationHumanStream.InternalGetGoalWeightPosition_Injected(ref this, index);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00009CEF File Offset: 0x00007EEF
		public float InternalGetGoalWeightRotation(AvatarIKGoal index)
		{
			return AnimationHumanStream.InternalGetGoalWeightRotation_Injected(ref this, index);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00009CF8 File Offset: 0x00007EF8
		public Vector3 InternalGetHintPosition(AvatarIKHint index)
		{
			Vector3 vector;
			AnimationHumanStream.InternalGetHintPosition_Injected(ref this, index, out vector);
			return vector;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00009D0F File Offset: 0x00007F0F
		public void InternalSetHintPosition(AvatarIKHint index, Vector3 pos)
		{
			AnimationHumanStream.InternalSetHintPosition_Injected(ref this, index, ref pos);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00009D1A File Offset: 0x00007F1A
		public void InternalSetHintWeightPosition(AvatarIKHint index, float value)
		{
			AnimationHumanStream.InternalSetHintWeightPosition_Injected(ref this, index, value);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00009D24 File Offset: 0x00007F24
		public float InternalGetHintWeightPosition(AvatarIKHint index)
		{
			return AnimationHumanStream.InternalGetHintWeightPosition_Injected(ref this, index);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00009D2D File Offset: 0x00007F2D
		public void InternalSetLookAtPosition(Vector3 lookAtPosition)
		{
			AnimationHumanStream.InternalSetLookAtPosition_Injected(ref this, ref lookAtPosition);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00009D37 File Offset: 0x00007F37
		public void InternalSetLookAtClampWeight(float weight)
		{
			AnimationHumanStream.InternalSetLookAtClampWeight_Injected(ref this, weight);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00009D40 File Offset: 0x00007F40
		public void InternalSetLookAtBodyWeight(float weight)
		{
			AnimationHumanStream.InternalSetLookAtBodyWeight_Injected(ref this, weight);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00009D49 File Offset: 0x00007F49
		public void InternalSetLookAtHeadWeight(float weight)
		{
			AnimationHumanStream.InternalSetLookAtHeadWeight_Injected(ref this, weight);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00009D52 File Offset: 0x00007F52
		public void InternalSetLookAtEyesWeight(float weight)
		{
			AnimationHumanStream.InternalSetLookAtEyesWeight_Injected(ref this, weight);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00009D5B File Offset: 0x00007F5B
		public void InternalSolveIK()
		{
			AnimationHumanStream.InternalSolveIK_Injected(ref this);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00009D63 File Offset: 0x00007F63
		public static float GetHumanScale_Injected(ref AnimationHumanStream _unity_self)
		{
			return AnimationHumanStream.GetHumanScale_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00009D73 File Offset: 0x00007F73
		public static float GetFootHeight_Injected(ref AnimationHumanStream _unity_self, bool left)
		{
			return AnimationHumanStream.GetFootHeight_InjectedDelegateField(ref _unity_self, left);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00009D87 File Offset: 0x00007F87
		public static void InternalResetToStancePose_Injected(ref AnimationHumanStream _unity_self)
		{
			AnimationHumanStream.InternalResetToStancePose_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00009D97 File Offset: 0x00007F97
		public static void InternalGetGoalPositionFromPose_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, out Vector3 ret)
		{
			AnimationHumanStream.InternalGetGoalPositionFromPose_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00009DAF File Offset: 0x00007FAF
		public static void InternalGetGoalRotationFromPose_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, out Quaternion ret)
		{
			AnimationHumanStream.InternalGetGoalRotationFromPose_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00009DC7 File Offset: 0x00007FC7
		public static void InternalGetBodyLocalPosition_Injected(ref AnimationHumanStream _unity_self, out Vector3 ret)
		{
			AnimationHumanStream.InternalGetBodyLocalPosition_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00009DDB File Offset: 0x00007FDB
		public static void InternalSetBodyLocalPosition_Injected(ref AnimationHumanStream _unity_self, ref Vector3 value)
		{
			AnimationHumanStream.InternalSetBodyLocalPosition_InjectedDelegateField(ref _unity_self, ref value);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00009DEF File Offset: 0x00007FEF
		public static void InternalGetBodyLocalRotation_Injected(ref AnimationHumanStream _unity_self, out Quaternion ret)
		{
			AnimationHumanStream.InternalGetBodyLocalRotation_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00009E03 File Offset: 0x00008003
		public static void InternalSetBodyLocalRotation_Injected(ref AnimationHumanStream _unity_self, ref Quaternion value)
		{
			AnimationHumanStream.InternalSetBodyLocalRotation_InjectedDelegateField(ref _unity_self, ref value);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00009E17 File Offset: 0x00008017
		public static void InternalGetBodyPosition_Injected(ref AnimationHumanStream _unity_self, out Vector3 ret)
		{
			AnimationHumanStream.InternalGetBodyPosition_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00009E2B File Offset: 0x0000802B
		public static void InternalSetBodyPosition_Injected(ref AnimationHumanStream _unity_self, ref Vector3 value)
		{
			AnimationHumanStream.InternalSetBodyPosition_InjectedDelegateField(ref _unity_self, ref value);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00009E3F File Offset: 0x0000803F
		public static void InternalGetBodyRotation_Injected(ref AnimationHumanStream _unity_self, out Quaternion ret)
		{
			AnimationHumanStream.InternalGetBodyRotation_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00009E53 File Offset: 0x00008053
		public static void InternalSetBodyRotation_Injected(ref AnimationHumanStream _unity_self, ref Quaternion value)
		{
			AnimationHumanStream.InternalSetBodyRotation_InjectedDelegateField(ref _unity_self, ref value);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00009E67 File Offset: 0x00008067
		public static float InternalGetMuscle_Injected(ref AnimationHumanStream _unity_self, ref MuscleHandle muscle)
		{
			return AnimationHumanStream.InternalGetMuscle_InjectedDelegateField(ref _unity_self, ref muscle);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00009E7B File Offset: 0x0000807B
		public static void InternalSetMuscle_Injected(ref AnimationHumanStream _unity_self, ref MuscleHandle muscle, float value)
		{
			AnimationHumanStream.InternalSetMuscle_InjectedDelegateField(ref _unity_self, ref muscle, value);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00009E93 File Offset: 0x00008093
		public static void GetLeftFootVelocity_Injected(ref AnimationHumanStream _unity_self, out Vector3 ret)
		{
			AnimationHumanStream.GetLeftFootVelocity_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00009EA7 File Offset: 0x000080A7
		public static void GetRightFootVelocity_Injected(ref AnimationHumanStream _unity_self, out Vector3 ret)
		{
			AnimationHumanStream.GetRightFootVelocity_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00009EBB File Offset: 0x000080BB
		public static void InternalGetGoalLocalPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, out Vector3 ret)
		{
			AnimationHumanStream.InternalGetGoalLocalPosition_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00009ED3 File Offset: 0x000080D3
		public static void InternalSetGoalLocalPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, ref Vector3 pos)
		{
			AnimationHumanStream.InternalSetGoalLocalPosition_InjectedDelegateField(ref _unity_self, index, ref pos);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00009EEB File Offset: 0x000080EB
		public static void InternalGetGoalLocalRotation_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, out Quaternion ret)
		{
			AnimationHumanStream.InternalGetGoalLocalRotation_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00009F03 File Offset: 0x00008103
		public static void InternalSetGoalLocalRotation_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, ref Quaternion rot)
		{
			AnimationHumanStream.InternalSetGoalLocalRotation_InjectedDelegateField(ref _unity_self, index, ref rot);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00009F1B File Offset: 0x0000811B
		public static void InternalGetGoalPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, out Vector3 ret)
		{
			AnimationHumanStream.InternalGetGoalPosition_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00009F33 File Offset: 0x00008133
		public static void InternalSetGoalPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, ref Vector3 pos)
		{
			AnimationHumanStream.InternalSetGoalPosition_InjectedDelegateField(ref _unity_self, index, ref pos);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00009F4B File Offset: 0x0000814B
		public static void InternalGetGoalRotation_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, out Quaternion ret)
		{
			AnimationHumanStream.InternalGetGoalRotation_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00009F63 File Offset: 0x00008163
		public static void InternalSetGoalRotation_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, ref Quaternion rot)
		{
			AnimationHumanStream.InternalSetGoalRotation_InjectedDelegateField(ref _unity_self, index, ref rot);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00009F7B File Offset: 0x0000817B
		public static void InternalSetGoalWeightPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, float value)
		{
			AnimationHumanStream.InternalSetGoalWeightPosition_InjectedDelegateField(ref _unity_self, index, value);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00009F93 File Offset: 0x00008193
		public static void InternalSetGoalWeightRotation_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index, float value)
		{
			AnimationHumanStream.InternalSetGoalWeightRotation_InjectedDelegateField(ref _unity_self, index, value);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00009FAB File Offset: 0x000081AB
		public static float InternalGetGoalWeightPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index)
		{
			return AnimationHumanStream.InternalGetGoalWeightPosition_InjectedDelegateField(ref _unity_self, index);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00009FBF File Offset: 0x000081BF
		public static float InternalGetGoalWeightRotation_Injected(ref AnimationHumanStream _unity_self, AvatarIKGoal index)
		{
			return AnimationHumanStream.InternalGetGoalWeightRotation_InjectedDelegateField(ref _unity_self, index);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00009FD3 File Offset: 0x000081D3
		public static void InternalGetHintPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKHint index, out Vector3 ret)
		{
			AnimationHumanStream.InternalGetHintPosition_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00009FEB File Offset: 0x000081EB
		public static void InternalSetHintPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKHint index, ref Vector3 pos)
		{
			AnimationHumanStream.InternalSetHintPosition_InjectedDelegateField(ref _unity_self, index, ref pos);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000A003 File Offset: 0x00008203
		public static void InternalSetHintWeightPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKHint index, float value)
		{
			AnimationHumanStream.InternalSetHintWeightPosition_InjectedDelegateField(ref _unity_self, index, value);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000A01B File Offset: 0x0000821B
		public static float InternalGetHintWeightPosition_Injected(ref AnimationHumanStream _unity_self, AvatarIKHint index)
		{
			return AnimationHumanStream.InternalGetHintWeightPosition_InjectedDelegateField(ref _unity_self, index);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000A02F File Offset: 0x0000822F
		public static void InternalSetLookAtPosition_Injected(ref AnimationHumanStream _unity_self, ref Vector3 lookAtPosition)
		{
			AnimationHumanStream.InternalSetLookAtPosition_InjectedDelegateField(ref _unity_self, ref lookAtPosition);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0000A043 File Offset: 0x00008243
		public static void InternalSetLookAtClampWeight_Injected(ref AnimationHumanStream _unity_self, float weight)
		{
			AnimationHumanStream.InternalSetLookAtClampWeight_InjectedDelegateField(ref _unity_self, weight);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0000A057 File Offset: 0x00008257
		public static void InternalSetLookAtBodyWeight_Injected(ref AnimationHumanStream _unity_self, float weight)
		{
			AnimationHumanStream.InternalSetLookAtBodyWeight_InjectedDelegateField(ref _unity_self, weight);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0000A06B File Offset: 0x0000826B
		public static void InternalSetLookAtHeadWeight_Injected(ref AnimationHumanStream _unity_self, float weight)
		{
			AnimationHumanStream.InternalSetLookAtHeadWeight_InjectedDelegateField(ref _unity_self, weight);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0000A07F File Offset: 0x0000827F
		public static void InternalSetLookAtEyesWeight_Injected(ref AnimationHumanStream _unity_self, float weight)
		{
			AnimationHumanStream.InternalSetLookAtEyesWeight_InjectedDelegateField(ref _unity_self, weight);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000A093 File Offset: 0x00008293
		public static void InternalSolveIK_Injected(ref AnimationHumanStream _unity_self)
		{
			AnimationHumanStream.InternalSolveIK_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_stream;

		// Token: 0x0400019B RID: 411
		[FieldOffset(0)]
		public IntPtr stream;

		// Token: 0x0400019C RID: 412
		private static readonly AnimationHumanStream.GetHumanScale_InjectedDelegate GetHumanScale_InjectedDelegateField;

		// Token: 0x0400019D RID: 413
		private static readonly AnimationHumanStream.GetFootHeight_InjectedDelegate GetFootHeight_InjectedDelegateField;

		// Token: 0x0400019E RID: 414
		private static readonly AnimationHumanStream.InternalResetToStancePose_InjectedDelegate InternalResetToStancePose_InjectedDelegateField;

		// Token: 0x0400019F RID: 415
		private static readonly AnimationHumanStream.InternalGetGoalPositionFromPose_InjectedDelegate InternalGetGoalPositionFromPose_InjectedDelegateField;

		// Token: 0x040001A0 RID: 416
		private static readonly AnimationHumanStream.InternalGetGoalRotationFromPose_InjectedDelegate InternalGetGoalRotationFromPose_InjectedDelegateField;

		// Token: 0x040001A1 RID: 417
		private static readonly AnimationHumanStream.InternalGetBodyLocalPosition_InjectedDelegate InternalGetBodyLocalPosition_InjectedDelegateField;

		// Token: 0x040001A2 RID: 418
		private static readonly AnimationHumanStream.InternalSetBodyLocalPosition_InjectedDelegate InternalSetBodyLocalPosition_InjectedDelegateField;

		// Token: 0x040001A3 RID: 419
		private static readonly AnimationHumanStream.InternalGetBodyLocalRotation_InjectedDelegate InternalGetBodyLocalRotation_InjectedDelegateField;

		// Token: 0x040001A4 RID: 420
		private static readonly AnimationHumanStream.InternalSetBodyLocalRotation_InjectedDelegate InternalSetBodyLocalRotation_InjectedDelegateField;

		// Token: 0x040001A5 RID: 421
		private static readonly AnimationHumanStream.InternalGetBodyPosition_InjectedDelegate InternalGetBodyPosition_InjectedDelegateField;

		// Token: 0x040001A6 RID: 422
		private static readonly AnimationHumanStream.InternalSetBodyPosition_InjectedDelegate InternalSetBodyPosition_InjectedDelegateField;

		// Token: 0x040001A7 RID: 423
		private static readonly AnimationHumanStream.InternalGetBodyRotation_InjectedDelegate InternalGetBodyRotation_InjectedDelegateField;

		// Token: 0x040001A8 RID: 424
		private static readonly AnimationHumanStream.InternalSetBodyRotation_InjectedDelegate InternalSetBodyRotation_InjectedDelegateField;

		// Token: 0x040001A9 RID: 425
		private static readonly AnimationHumanStream.InternalGetMuscle_InjectedDelegate InternalGetMuscle_InjectedDelegateField;

		// Token: 0x040001AA RID: 426
		private static readonly AnimationHumanStream.InternalSetMuscle_InjectedDelegate InternalSetMuscle_InjectedDelegateField;

		// Token: 0x040001AB RID: 427
		private static readonly AnimationHumanStream.GetLeftFootVelocity_InjectedDelegate GetLeftFootVelocity_InjectedDelegateField;

		// Token: 0x040001AC RID: 428
		private static readonly AnimationHumanStream.GetRightFootVelocity_InjectedDelegate GetRightFootVelocity_InjectedDelegateField;

		// Token: 0x040001AD RID: 429
		private static readonly AnimationHumanStream.InternalGetGoalLocalPosition_InjectedDelegate InternalGetGoalLocalPosition_InjectedDelegateField;

		// Token: 0x040001AE RID: 430
		private static readonly AnimationHumanStream.InternalSetGoalLocalPosition_InjectedDelegate InternalSetGoalLocalPosition_InjectedDelegateField;

		// Token: 0x040001AF RID: 431
		private static readonly AnimationHumanStream.InternalGetGoalLocalRotation_InjectedDelegate InternalGetGoalLocalRotation_InjectedDelegateField;

		// Token: 0x040001B0 RID: 432
		private static readonly AnimationHumanStream.InternalSetGoalLocalRotation_InjectedDelegate InternalSetGoalLocalRotation_InjectedDelegateField;

		// Token: 0x040001B1 RID: 433
		private static readonly AnimationHumanStream.InternalGetGoalPosition_InjectedDelegate InternalGetGoalPosition_InjectedDelegateField;

		// Token: 0x040001B2 RID: 434
		private static readonly AnimationHumanStream.InternalSetGoalPosition_InjectedDelegate InternalSetGoalPosition_InjectedDelegateField;

		// Token: 0x040001B3 RID: 435
		private static readonly AnimationHumanStream.InternalGetGoalRotation_InjectedDelegate InternalGetGoalRotation_InjectedDelegateField;

		// Token: 0x040001B4 RID: 436
		private static readonly AnimationHumanStream.InternalSetGoalRotation_InjectedDelegate InternalSetGoalRotation_InjectedDelegateField;

		// Token: 0x040001B5 RID: 437
		private static readonly AnimationHumanStream.InternalSetGoalWeightPosition_InjectedDelegate InternalSetGoalWeightPosition_InjectedDelegateField;

		// Token: 0x040001B6 RID: 438
		private static readonly AnimationHumanStream.InternalSetGoalWeightRotation_InjectedDelegate InternalSetGoalWeightRotation_InjectedDelegateField;

		// Token: 0x040001B7 RID: 439
		private static readonly AnimationHumanStream.InternalGetGoalWeightPosition_InjectedDelegate InternalGetGoalWeightPosition_InjectedDelegateField;

		// Token: 0x040001B8 RID: 440
		private static readonly AnimationHumanStream.InternalGetGoalWeightRotation_InjectedDelegate InternalGetGoalWeightRotation_InjectedDelegateField;

		// Token: 0x040001B9 RID: 441
		private static readonly AnimationHumanStream.InternalGetHintPosition_InjectedDelegate InternalGetHintPosition_InjectedDelegateField;

		// Token: 0x040001BA RID: 442
		private static readonly AnimationHumanStream.InternalSetHintPosition_InjectedDelegate InternalSetHintPosition_InjectedDelegateField;

		// Token: 0x040001BB RID: 443
		private static readonly AnimationHumanStream.InternalSetHintWeightPosition_InjectedDelegate InternalSetHintWeightPosition_InjectedDelegateField;

		// Token: 0x040001BC RID: 444
		private static readonly AnimationHumanStream.InternalGetHintWeightPosition_InjectedDelegate InternalGetHintWeightPosition_InjectedDelegateField;

		// Token: 0x040001BD RID: 445
		private static readonly AnimationHumanStream.InternalSetLookAtPosition_InjectedDelegate InternalSetLookAtPosition_InjectedDelegateField;

		// Token: 0x040001BE RID: 446
		private static readonly AnimationHumanStream.InternalSetLookAtClampWeight_InjectedDelegate InternalSetLookAtClampWeight_InjectedDelegateField;

		// Token: 0x040001BF RID: 447
		private static readonly AnimationHumanStream.InternalSetLookAtBodyWeight_InjectedDelegate InternalSetLookAtBodyWeight_InjectedDelegateField;

		// Token: 0x040001C0 RID: 448
		private static readonly AnimationHumanStream.InternalSetLookAtHeadWeight_InjectedDelegate InternalSetLookAtHeadWeight_InjectedDelegateField;

		// Token: 0x040001C1 RID: 449
		private static readonly AnimationHumanStream.InternalSetLookAtEyesWeight_InjectedDelegate InternalSetLookAtEyesWeight_InjectedDelegateField;

		// Token: 0x040001C2 RID: 450
		private static readonly AnimationHumanStream.InternalSolveIK_InjectedDelegate InternalSolveIK_InjectedDelegateField;

		// Token: 0x020000FA RID: 250
		// (Invoke) Token: 0x060004D1 RID: 1233
		private delegate float GetHumanScale_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x020000FB RID: 251
		// (Invoke) Token: 0x060004D3 RID: 1235
		private delegate float GetFootHeight_InjectedDelegate(IntPtr _unity_self, bool left);

		// Token: 0x020000FC RID: 252
		// (Invoke) Token: 0x060004D5 RID: 1237
		private delegate void InternalResetToStancePose_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x020000FD RID: 253
		// (Invoke) Token: 0x060004D7 RID: 1239
		private delegate void InternalGetGoalPositionFromPose_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, [Out] IntPtr ret);

		// Token: 0x020000FE RID: 254
		// (Invoke) Token: 0x060004D9 RID: 1241
		private delegate void InternalGetGoalRotationFromPose_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, [Out] IntPtr ret);

		// Token: 0x020000FF RID: 255
		// (Invoke) Token: 0x060004DB RID: 1243
		private delegate void InternalGetBodyLocalPosition_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000100 RID: 256
		// (Invoke) Token: 0x060004DD RID: 1245
		private delegate void InternalSetBodyLocalPosition_InjectedDelegate(IntPtr _unity_self, IntPtr value);

		// Token: 0x02000101 RID: 257
		// (Invoke) Token: 0x060004DF RID: 1247
		private delegate void InternalGetBodyLocalRotation_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000102 RID: 258
		// (Invoke) Token: 0x060004E1 RID: 1249
		private delegate void InternalSetBodyLocalRotation_InjectedDelegate(IntPtr _unity_self, IntPtr value);

		// Token: 0x02000103 RID: 259
		// (Invoke) Token: 0x060004E3 RID: 1251
		private delegate void InternalGetBodyPosition_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000104 RID: 260
		// (Invoke) Token: 0x060004E5 RID: 1253
		private delegate void InternalSetBodyPosition_InjectedDelegate(IntPtr _unity_self, IntPtr value);

		// Token: 0x02000105 RID: 261
		// (Invoke) Token: 0x060004E7 RID: 1255
		private delegate void InternalGetBodyRotation_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000106 RID: 262
		// (Invoke) Token: 0x060004E9 RID: 1257
		private delegate void InternalSetBodyRotation_InjectedDelegate(IntPtr _unity_self, IntPtr value);

		// Token: 0x02000107 RID: 263
		// (Invoke) Token: 0x060004EB RID: 1259
		private delegate float InternalGetMuscle_InjectedDelegate(IntPtr _unity_self, IntPtr muscle);

		// Token: 0x02000108 RID: 264
		// (Invoke) Token: 0x060004ED RID: 1261
		private delegate void InternalSetMuscle_InjectedDelegate(IntPtr _unity_self, IntPtr muscle, float value);

		// Token: 0x02000109 RID: 265
		// (Invoke) Token: 0x060004EF RID: 1263
		private delegate void GetLeftFootVelocity_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x0200010A RID: 266
		// (Invoke) Token: 0x060004F1 RID: 1265
		private delegate void GetRightFootVelocity_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x0200010B RID: 267
		// (Invoke) Token: 0x060004F3 RID: 1267
		private delegate void InternalGetGoalLocalPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, [Out] IntPtr ret);

		// Token: 0x0200010C RID: 268
		// (Invoke) Token: 0x060004F5 RID: 1269
		private delegate void InternalSetGoalLocalPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, IntPtr pos);

		// Token: 0x0200010D RID: 269
		// (Invoke) Token: 0x060004F7 RID: 1271
		private delegate void InternalGetGoalLocalRotation_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, [Out] IntPtr ret);

		// Token: 0x0200010E RID: 270
		// (Invoke) Token: 0x060004F9 RID: 1273
		private delegate void InternalSetGoalLocalRotation_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, IntPtr rot);

		// Token: 0x0200010F RID: 271
		// (Invoke) Token: 0x060004FB RID: 1275
		private delegate void InternalGetGoalPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, [Out] IntPtr ret);

		// Token: 0x02000110 RID: 272
		// (Invoke) Token: 0x060004FD RID: 1277
		private delegate void InternalSetGoalPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, IntPtr pos);

		// Token: 0x02000111 RID: 273
		// (Invoke) Token: 0x060004FF RID: 1279
		private delegate void InternalGetGoalRotation_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, [Out] IntPtr ret);

		// Token: 0x02000112 RID: 274
		// (Invoke) Token: 0x06000501 RID: 1281
		private delegate void InternalSetGoalRotation_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, IntPtr rot);

		// Token: 0x02000113 RID: 275
		// (Invoke) Token: 0x06000503 RID: 1283
		private delegate void InternalSetGoalWeightPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, float value);

		// Token: 0x02000114 RID: 276
		// (Invoke) Token: 0x06000505 RID: 1285
		private delegate void InternalSetGoalWeightRotation_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index, float value);

		// Token: 0x02000115 RID: 277
		// (Invoke) Token: 0x06000507 RID: 1287
		private delegate float InternalGetGoalWeightPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index);

		// Token: 0x02000116 RID: 278
		// (Invoke) Token: 0x06000509 RID: 1289
		private delegate float InternalGetGoalWeightRotation_InjectedDelegate(IntPtr _unity_self, AvatarIKGoal index);

		// Token: 0x02000117 RID: 279
		// (Invoke) Token: 0x0600050B RID: 1291
		private delegate void InternalGetHintPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKHint index, [Out] IntPtr ret);

		// Token: 0x02000118 RID: 280
		// (Invoke) Token: 0x0600050D RID: 1293
		private delegate void InternalSetHintPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKHint index, IntPtr pos);

		// Token: 0x02000119 RID: 281
		// (Invoke) Token: 0x0600050F RID: 1295
		private delegate void InternalSetHintWeightPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKHint index, float value);

		// Token: 0x0200011A RID: 282
		// (Invoke) Token: 0x06000511 RID: 1297
		private delegate float InternalGetHintWeightPosition_InjectedDelegate(IntPtr _unity_self, AvatarIKHint index);

		// Token: 0x0200011B RID: 283
		// (Invoke) Token: 0x06000513 RID: 1299
		private delegate void InternalSetLookAtPosition_InjectedDelegate(IntPtr _unity_self, IntPtr lookAtPosition);

		// Token: 0x0200011C RID: 284
		// (Invoke) Token: 0x06000515 RID: 1301
		private delegate void InternalSetLookAtClampWeight_InjectedDelegate(IntPtr _unity_self, float weight);

		// Token: 0x0200011D RID: 285
		// (Invoke) Token: 0x06000517 RID: 1303
		private delegate void InternalSetLookAtBodyWeight_InjectedDelegate(IntPtr _unity_self, float weight);

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x06000519 RID: 1305
		private delegate void InternalSetLookAtHeadWeight_InjectedDelegate(IntPtr _unity_self, float weight);

		// Token: 0x0200011F RID: 287
		// (Invoke) Token: 0x0600051B RID: 1307
		private delegate void InternalSetLookAtEyesWeight_InjectedDelegate(IntPtr _unity_self, float weight);

		// Token: 0x02000120 RID: 288
		// (Invoke) Token: 0x0600051D RID: 1309
		private delegate void InternalSolveIK_InjectedDelegate(IntPtr _unity_self);
	}
}
