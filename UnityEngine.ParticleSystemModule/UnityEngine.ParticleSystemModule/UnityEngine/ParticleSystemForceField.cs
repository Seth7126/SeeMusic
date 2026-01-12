using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x0200007C RID: 124
	public class ParticleSystemForceField : Behaviour
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00007AC3 File Offset: 0x00005CC3
		// (set) Token: 0x0600021F RID: 543 RVA: 0x00007D01 File Offset: 0x00005F01
		public ParticleSystemForceFieldShape shape
		{
			get
			{
				return ParticleSystemForceField.get_shapeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_shapeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00007D17 File Offset: 0x00005F17
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00007D29 File Offset: 0x00005F29
		public float startRange
		{
			get
			{
				return ParticleSystemForceField.get_startRangeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_startRangeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00007D3F File Offset: 0x00005F3F
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00007D51 File Offset: 0x00005F51
		public float endRange
		{
			get
			{
				return ParticleSystemForceField.get_endRangeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_endRangeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00007D67 File Offset: 0x00005F67
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00007D79 File Offset: 0x00005F79
		public float length
		{
			get
			{
				return ParticleSystemForceField.get_lengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_lengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00007D8F File Offset: 0x00005F8F
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00007DA1 File Offset: 0x00005FA1
		public float gravityFocus
		{
			get
			{
				return ParticleSystemForceField.get_gravityFocusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_gravityFocusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00007DB8 File Offset: 0x00005FB8
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00007DCE File Offset: 0x00005FCE
		public Vector2 rotationRandomness
		{
			get
			{
				Vector2 vector;
				this.get_rotationRandomness_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_rotationRandomness_Injected(ref value);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00007DD8 File Offset: 0x00005FD8
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00007DEA File Offset: 0x00005FEA
		public bool multiplyDragByParticleSize
		{
			get
			{
				return ParticleSystemForceField.get_multiplyDragByParticleSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_multiplyDragByParticleSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00007E00 File Offset: 0x00006000
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00007E12 File Offset: 0x00006012
		public bool multiplyDragByParticleVelocity
		{
			get
			{
				return ParticleSystemForceField.get_multiplyDragByParticleVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemForceField.set_multiplyDragByParticleVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00007E28 File Offset: 0x00006028
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00007E5D File Offset: 0x0000605D
		public Texture3D vectorField
		{
			get
			{
				IntPtr intPtr = ParticleSystemForceField.get_vectorFieldDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
			}
			set
			{
				ParticleSystemForceField.set_vectorFieldDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00007E78 File Offset: 0x00006078
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00007E8E File Offset: 0x0000608E
		public ParticleSystem.MinMaxCurve directionX
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_directionX_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_directionX_Injected(ref value);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00007E98 File Offset: 0x00006098
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00007EAE File Offset: 0x000060AE
		public ParticleSystem.MinMaxCurve directionY
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_directionY_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_directionY_Injected(ref value);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00007EB8 File Offset: 0x000060B8
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00007ECE File Offset: 0x000060CE
		public ParticleSystem.MinMaxCurve directionZ
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_directionZ_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_directionZ_Injected(ref value);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00007ED8 File Offset: 0x000060D8
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00007EEE File Offset: 0x000060EE
		public ParticleSystem.MinMaxCurve gravity
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_gravity_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_gravity_Injected(ref value);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00007EF8 File Offset: 0x000060F8
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00007F0E File Offset: 0x0000610E
		public ParticleSystem.MinMaxCurve rotationSpeed
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_rotationSpeed_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_rotationSpeed_Injected(ref value);
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00007F18 File Offset: 0x00006118
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00007F2E File Offset: 0x0000612E
		public ParticleSystem.MinMaxCurve rotationAttraction
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_rotationAttraction_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_rotationAttraction_Injected(ref value);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00007F38 File Offset: 0x00006138
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00007F4E File Offset: 0x0000614E
		public ParticleSystem.MinMaxCurve drag
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_drag_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_drag_Injected(ref value);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00007F58 File Offset: 0x00006158
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00007F6E File Offset: 0x0000616E
		public ParticleSystem.MinMaxCurve vectorFieldSpeed
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_vectorFieldSpeed_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_vectorFieldSpeed_Injected(ref value);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00007F78 File Offset: 0x00006178
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00007F8E File Offset: 0x0000618E
		public ParticleSystem.MinMaxCurve vectorFieldAttraction
		{
			get
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				this.get_vectorFieldAttraction_Injected(out minMaxCurve);
				return minMaxCurve;
			}
			set
			{
				this.set_vectorFieldAttraction_Injected(ref value);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00007F98 File Offset: 0x00006198
		public void get_rotationRandomness_Injected(out Vector2 ret)
		{
			ParticleSystemForceField.get_rotationRandomness_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00007FAE File Offset: 0x000061AE
		public void set_rotationRandomness_Injected(ref Vector2 value)
		{
			ParticleSystemForceField.set_rotationRandomness_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00007FC4 File Offset: 0x000061C4
		public unsafe void get_directionX_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_directionX_InjectedDelegate get_directionX_InjectedDelegate = ParticleSystemForceField.get_directionX_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_directionX_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00007FF4 File Offset: 0x000061F4
		public unsafe void set_directionX_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_directionX_InjectedDelegate set_directionX_InjectedDelegate = ParticleSystemForceField.set_directionX_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_directionX_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00008024 File Offset: 0x00006224
		public unsafe void get_directionY_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_directionY_InjectedDelegate get_directionY_InjectedDelegate = ParticleSystemForceField.get_directionY_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_directionY_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00008054 File Offset: 0x00006254
		public unsafe void set_directionY_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_directionY_InjectedDelegate set_directionY_InjectedDelegate = ParticleSystemForceField.set_directionY_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_directionY_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00008084 File Offset: 0x00006284
		public unsafe void get_directionZ_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_directionZ_InjectedDelegate get_directionZ_InjectedDelegate = ParticleSystemForceField.get_directionZ_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_directionZ_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000080B4 File Offset: 0x000062B4
		public unsafe void set_directionZ_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_directionZ_InjectedDelegate set_directionZ_InjectedDelegate = ParticleSystemForceField.set_directionZ_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_directionZ_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000080E4 File Offset: 0x000062E4
		public unsafe void get_gravity_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_gravity_InjectedDelegate get_gravity_InjectedDelegate = ParticleSystemForceField.get_gravity_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_gravity_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00008114 File Offset: 0x00006314
		public unsafe void set_gravity_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_gravity_InjectedDelegate set_gravity_InjectedDelegate = ParticleSystemForceField.set_gravity_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_gravity_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00008144 File Offset: 0x00006344
		public unsafe void get_rotationSpeed_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_rotationSpeed_InjectedDelegate get_rotationSpeed_InjectedDelegate = ParticleSystemForceField.get_rotationSpeed_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_rotationSpeed_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00008174 File Offset: 0x00006374
		public unsafe void set_rotationSpeed_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_rotationSpeed_InjectedDelegate set_rotationSpeed_InjectedDelegate = ParticleSystemForceField.set_rotationSpeed_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_rotationSpeed_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000081A4 File Offset: 0x000063A4
		public unsafe void get_rotationAttraction_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_rotationAttraction_InjectedDelegate get_rotationAttraction_InjectedDelegate = ParticleSystemForceField.get_rotationAttraction_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_rotationAttraction_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000081D4 File Offset: 0x000063D4
		public unsafe void set_rotationAttraction_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_rotationAttraction_InjectedDelegate set_rotationAttraction_InjectedDelegate = ParticleSystemForceField.set_rotationAttraction_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_rotationAttraction_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00008204 File Offset: 0x00006404
		public unsafe void get_drag_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_drag_InjectedDelegate get_drag_InjectedDelegate = ParticleSystemForceField.get_drag_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_drag_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00008234 File Offset: 0x00006434
		public unsafe void set_drag_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_drag_InjectedDelegate set_drag_InjectedDelegate = ParticleSystemForceField.set_drag_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_drag_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00008264 File Offset: 0x00006464
		public unsafe void get_vectorFieldSpeed_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_vectorFieldSpeed_InjectedDelegate get_vectorFieldSpeed_InjectedDelegate = ParticleSystemForceField.get_vectorFieldSpeed_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_vectorFieldSpeed_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00008294 File Offset: 0x00006494
		public unsafe void set_vectorFieldSpeed_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_vectorFieldSpeed_InjectedDelegate set_vectorFieldSpeed_InjectedDelegate = ParticleSystemForceField.set_vectorFieldSpeed_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_vectorFieldSpeed_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000082C4 File Offset: 0x000064C4
		public unsafe void get_vectorFieldAttraction_Injected(out ParticleSystem.MinMaxCurve ret)
		{
			ParticleSystemForceField.get_vectorFieldAttraction_InjectedDelegate get_vectorFieldAttraction_InjectedDelegate = ParticleSystemForceField.get_vectorFieldAttraction_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(ret);
			get_vectorFieldAttraction_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000082F4 File Offset: 0x000064F4
		public unsafe void set_vectorFieldAttraction_Injected(ref ParticleSystem.MinMaxCurve value)
		{
			ParticleSystemForceField.set_vectorFieldAttraction_InjectedDelegate set_vectorFieldAttraction_InjectedDelegate = ParticleSystemForceField.set_vectorFieldAttraction_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			set_vectorFieldAttraction_InjectedDelegate(intPtr, &intPtr2);
		}

		// Token: 0x04000150 RID: 336
		private static readonly ParticleSystemForceField.get_shapeDelegate get_shapeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_shapeDelegate>("UnityEngine.ParticleSystemForceField::get_shape");

		// Token: 0x04000151 RID: 337
		private static readonly ParticleSystemForceField.set_shapeDelegate set_shapeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_shapeDelegate>("UnityEngine.ParticleSystemForceField::set_shape");

		// Token: 0x04000152 RID: 338
		private static readonly ParticleSystemForceField.get_startRangeDelegate get_startRangeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_startRangeDelegate>("UnityEngine.ParticleSystemForceField::get_startRange");

		// Token: 0x04000153 RID: 339
		private static readonly ParticleSystemForceField.set_startRangeDelegate set_startRangeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_startRangeDelegate>("UnityEngine.ParticleSystemForceField::set_startRange");

		// Token: 0x04000154 RID: 340
		private static readonly ParticleSystemForceField.get_endRangeDelegate get_endRangeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_endRangeDelegate>("UnityEngine.ParticleSystemForceField::get_endRange");

		// Token: 0x04000155 RID: 341
		private static readonly ParticleSystemForceField.set_endRangeDelegate set_endRangeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_endRangeDelegate>("UnityEngine.ParticleSystemForceField::set_endRange");

		// Token: 0x04000156 RID: 342
		private static readonly ParticleSystemForceField.get_lengthDelegate get_lengthDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_lengthDelegate>("UnityEngine.ParticleSystemForceField::get_length");

		// Token: 0x04000157 RID: 343
		private static readonly ParticleSystemForceField.set_lengthDelegate set_lengthDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_lengthDelegate>("UnityEngine.ParticleSystemForceField::set_length");

		// Token: 0x04000158 RID: 344
		private static readonly ParticleSystemForceField.get_gravityFocusDelegate get_gravityFocusDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_gravityFocusDelegate>("UnityEngine.ParticleSystemForceField::get_gravityFocus");

		// Token: 0x04000159 RID: 345
		private static readonly ParticleSystemForceField.set_gravityFocusDelegate set_gravityFocusDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_gravityFocusDelegate>("UnityEngine.ParticleSystemForceField::set_gravityFocus");

		// Token: 0x0400015A RID: 346
		private static readonly ParticleSystemForceField.get_multiplyDragByParticleSizeDelegate get_multiplyDragByParticleSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_multiplyDragByParticleSizeDelegate>("UnityEngine.ParticleSystemForceField::get_multiplyDragByParticleSize");

		// Token: 0x0400015B RID: 347
		private static readonly ParticleSystemForceField.set_multiplyDragByParticleSizeDelegate set_multiplyDragByParticleSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_multiplyDragByParticleSizeDelegate>("UnityEngine.ParticleSystemForceField::set_multiplyDragByParticleSize");

		// Token: 0x0400015C RID: 348
		private static readonly ParticleSystemForceField.get_multiplyDragByParticleVelocityDelegate get_multiplyDragByParticleVelocityDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_multiplyDragByParticleVelocityDelegate>("UnityEngine.ParticleSystemForceField::get_multiplyDragByParticleVelocity");

		// Token: 0x0400015D RID: 349
		private static readonly ParticleSystemForceField.set_multiplyDragByParticleVelocityDelegate set_multiplyDragByParticleVelocityDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_multiplyDragByParticleVelocityDelegate>("UnityEngine.ParticleSystemForceField::set_multiplyDragByParticleVelocity");

		// Token: 0x0400015E RID: 350
		private static readonly ParticleSystemForceField.get_vectorFieldDelegate get_vectorFieldDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_vectorFieldDelegate>("UnityEngine.ParticleSystemForceField::get_vectorField");

		// Token: 0x0400015F RID: 351
		private static readonly ParticleSystemForceField.set_vectorFieldDelegate set_vectorFieldDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_vectorFieldDelegate>("UnityEngine.ParticleSystemForceField::set_vectorField");

		// Token: 0x04000160 RID: 352
		private static readonly ParticleSystemForceField.get_rotationRandomness_InjectedDelegate get_rotationRandomness_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_rotationRandomness_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_rotationRandomness_Injected");

		// Token: 0x04000161 RID: 353
		private static readonly ParticleSystemForceField.set_rotationRandomness_InjectedDelegate set_rotationRandomness_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_rotationRandomness_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_rotationRandomness_Injected");

		// Token: 0x04000162 RID: 354
		private static readonly ParticleSystemForceField.get_directionX_InjectedDelegate get_directionX_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_directionX_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_directionX_Injected");

		// Token: 0x04000163 RID: 355
		private static readonly ParticleSystemForceField.set_directionX_InjectedDelegate set_directionX_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_directionX_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_directionX_Injected");

		// Token: 0x04000164 RID: 356
		private static readonly ParticleSystemForceField.get_directionY_InjectedDelegate get_directionY_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_directionY_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_directionY_Injected");

		// Token: 0x04000165 RID: 357
		private static readonly ParticleSystemForceField.set_directionY_InjectedDelegate set_directionY_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_directionY_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_directionY_Injected");

		// Token: 0x04000166 RID: 358
		private static readonly ParticleSystemForceField.get_directionZ_InjectedDelegate get_directionZ_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_directionZ_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_directionZ_Injected");

		// Token: 0x04000167 RID: 359
		private static readonly ParticleSystemForceField.set_directionZ_InjectedDelegate set_directionZ_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_directionZ_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_directionZ_Injected");

		// Token: 0x04000168 RID: 360
		private static readonly ParticleSystemForceField.get_gravity_InjectedDelegate get_gravity_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_gravity_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_gravity_Injected");

		// Token: 0x04000169 RID: 361
		private static readonly ParticleSystemForceField.set_gravity_InjectedDelegate set_gravity_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_gravity_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_gravity_Injected");

		// Token: 0x0400016A RID: 362
		private static readonly ParticleSystemForceField.get_rotationSpeed_InjectedDelegate get_rotationSpeed_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_rotationSpeed_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_rotationSpeed_Injected");

		// Token: 0x0400016B RID: 363
		private static readonly ParticleSystemForceField.set_rotationSpeed_InjectedDelegate set_rotationSpeed_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_rotationSpeed_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_rotationSpeed_Injected");

		// Token: 0x0400016C RID: 364
		private static readonly ParticleSystemForceField.get_rotationAttraction_InjectedDelegate get_rotationAttraction_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_rotationAttraction_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_rotationAttraction_Injected");

		// Token: 0x0400016D RID: 365
		private static readonly ParticleSystemForceField.set_rotationAttraction_InjectedDelegate set_rotationAttraction_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_rotationAttraction_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_rotationAttraction_Injected");

		// Token: 0x0400016E RID: 366
		private static readonly ParticleSystemForceField.get_drag_InjectedDelegate get_drag_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_drag_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_drag_Injected");

		// Token: 0x0400016F RID: 367
		private static readonly ParticleSystemForceField.set_drag_InjectedDelegate set_drag_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_drag_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_drag_Injected");

		// Token: 0x04000170 RID: 368
		private static readonly ParticleSystemForceField.get_vectorFieldSpeed_InjectedDelegate get_vectorFieldSpeed_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_vectorFieldSpeed_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_vectorFieldSpeed_Injected");

		// Token: 0x04000171 RID: 369
		private static readonly ParticleSystemForceField.set_vectorFieldSpeed_InjectedDelegate set_vectorFieldSpeed_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_vectorFieldSpeed_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_vectorFieldSpeed_Injected");

		// Token: 0x04000172 RID: 370
		private static readonly ParticleSystemForceField.get_vectorFieldAttraction_InjectedDelegate get_vectorFieldAttraction_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.get_vectorFieldAttraction_InjectedDelegate>("UnityEngine.ParticleSystemForceField::get_vectorFieldAttraction_Injected");

		// Token: 0x04000173 RID: 371
		private static readonly ParticleSystemForceField.set_vectorFieldAttraction_InjectedDelegate set_vectorFieldAttraction_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemForceField.set_vectorFieldAttraction_InjectedDelegate>("UnityEngine.ParticleSystemForceField::set_vectorFieldAttraction_Injected");

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x06000257 RID: 599
		private delegate ParticleSystemForceFieldShape get_shapeDelegate(IntPtr @this);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x06000259 RID: 601
		private delegate void set_shapeDelegate(IntPtr @this, ParticleSystemForceFieldShape value);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x0600025B RID: 603
		private delegate float get_startRangeDelegate(IntPtr @this);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x0600025D RID: 605
		private delegate void set_startRangeDelegate(IntPtr @this, float value);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x0600025F RID: 607
		private delegate float get_endRangeDelegate(IntPtr @this);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x06000261 RID: 609
		private delegate void set_endRangeDelegate(IntPtr @this, float value);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x06000263 RID: 611
		private delegate float get_lengthDelegate(IntPtr @this);

		// Token: 0x02000084 RID: 132
		// (Invoke) Token: 0x06000265 RID: 613
		private delegate void set_lengthDelegate(IntPtr @this, float value);

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x06000267 RID: 615
		private delegate float get_gravityFocusDelegate(IntPtr @this);

		// Token: 0x02000086 RID: 134
		// (Invoke) Token: 0x06000269 RID: 617
		private delegate void set_gravityFocusDelegate(IntPtr @this, float value);

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x0600026B RID: 619
		private delegate bool get_multiplyDragByParticleSizeDelegate(IntPtr @this);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x0600026D RID: 621
		private delegate void set_multiplyDragByParticleSizeDelegate(IntPtr @this, bool value);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x0600026F RID: 623
		private delegate bool get_multiplyDragByParticleVelocityDelegate(IntPtr @this);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x06000271 RID: 625
		private delegate void set_multiplyDragByParticleVelocityDelegate(IntPtr @this, bool value);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x06000273 RID: 627
		private delegate IntPtr get_vectorFieldDelegate(IntPtr @this);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x06000275 RID: 629
		private delegate void set_vectorFieldDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200008D RID: 141
		// (Invoke) Token: 0x06000277 RID: 631
		private delegate void get_rotationRandomness_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x06000279 RID: 633
		private delegate void set_rotationRandomness_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x0600027B RID: 635
		private delegate void get_directionX_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x0600027D RID: 637
		private delegate void set_directionX_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x0600027F RID: 639
		private delegate void get_directionY_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x06000281 RID: 641
		private delegate void set_directionY_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x06000283 RID: 643
		private delegate void get_directionZ_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x06000285 RID: 645
		private delegate void set_directionZ_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x06000287 RID: 647
		private delegate void get_gravity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x06000289 RID: 649
		private delegate void set_gravity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x0600028B RID: 651
		private delegate void get_rotationSpeed_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000098 RID: 152
		// (Invoke) Token: 0x0600028D RID: 653
		private delegate void set_rotationSpeed_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x0600028F RID: 655
		private delegate void get_rotationAttraction_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x06000291 RID: 657
		private delegate void set_rotationAttraction_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x06000293 RID: 659
		private delegate void get_drag_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x06000295 RID: 661
		private delegate void set_drag_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x06000297 RID: 663
		private delegate void get_vectorFieldSpeed_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x06000299 RID: 665
		private delegate void set_vectorFieldSpeed_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x0600029B RID: 667
		private delegate void get_vectorFieldAttraction_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x0600029D RID: 669
		private delegate void set_vectorFieldAttraction_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
