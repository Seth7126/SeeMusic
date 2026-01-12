using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200003F RID: 63
	[StructLayout(2)]
	public struct ModifiableContactPair
	{
		// Token: 0x06000199 RID: 409 RVA: 0x00005B44 File Offset: 0x00003D44
		// Note: this type is marked as 'beforefieldinit'.
		static ModifiableContactPair()
		{
			Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "ModifiableContactPair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr);
			ModifiableContactPair.NativeFieldInfoPtr_actor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "actor");
			ModifiableContactPair.NativeFieldInfoPtr_otherActor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "otherActor");
			ModifiableContactPair.NativeFieldInfoPtr_shape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "shape");
			ModifiableContactPair.NativeFieldInfoPtr_otherShape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "otherShape");
			ModifiableContactPair.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "rotation");
			ModifiableContactPair.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "position");
			ModifiableContactPair.NativeFieldInfoPtr_otherRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "otherRotation");
			ModifiableContactPair.NativeFieldInfoPtr_otherPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "otherPosition");
			ModifiableContactPair.NativeFieldInfoPtr_numContacts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "numContacts");
			ModifiableContactPair.NativeFieldInfoPtr_contacts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, "contacts");
			ModifiableContactPair.ResolveColliderInstanceIDDelegateField = IL2CPP.ResolveICall<ModifiableContactPair.ResolveColliderInstanceIDDelegate>("UnityEngine.ModifiableContactPair::ResolveColliderInstanceID");
			ModifiableContactPair.ResolveBodyInstanceIDDelegateField = IL2CPP.ResolveICall<ModifiableContactPair.ResolveBodyInstanceIDDelegate>("UnityEngine.ModifiableContactPair::ResolveBodyInstanceID");
			ModifiableContactPair.TranslateTriangleIndexDelegateField = IL2CPP.ResolveICall<ModifiableContactPair.TranslateTriangleIndexDelegate>("UnityEngine.ModifiableContactPair::TranslateTriangleIndex");
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00005C69 File Offset: 0x00003E69
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ModifiableContactPair>.NativeClassPtr, ref this));
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00005C7B File Offset: 0x00003E7B
		public int colliderInstanceID
		{
			get
			{
				return ModifiableContactPair.ResolveColliderInstanceID(this.shape);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00005C88 File Offset: 0x00003E88
		public int otherColliderInstanceID
		{
			get
			{
				return ModifiableContactPair.ResolveColliderInstanceID(this.otherShape);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005C95 File Offset: 0x00003E95
		public int bodyInstanceID
		{
			get
			{
				return ModifiableContactPair.ResolveBodyInstanceID(this.actor);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00005CA2 File Offset: 0x00003EA2
		public int otherBodyInstanceID
		{
			get
			{
				return ModifiableContactPair.ResolveBodyInstanceID(this.otherActor);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00005CAF File Offset: 0x00003EAF
		public int contactCount
		{
			get
			{
				return this.numContacts;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00005CB8 File Offset: 0x00003EB8
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00005CD8 File Offset: 0x00003ED8
		public unsafe ModifiableMassProperties massProperties
		{
			get
			{
				return this.GetContactPatch()->massProperties;
			}
			set
			{
				ModifiableContactPatch* contactPatch = this.GetContactPatch();
				contactPatch->massProperties = value;
				ModifiableContactPatch* ptr = contactPatch;
				ptr->internalFlags = ptr->internalFlags | 8;
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00005D00 File Offset: 0x00003F00
		public unsafe Vector3 GetPoint(int i)
		{
			return this.GetContact(i)->contact;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00005D1E File Offset: 0x00003F1E
		public unsafe void SetPoint(int i, Vector3 v)
		{
			this.GetContact(i)->contact = v;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00005D30 File Offset: 0x00003F30
		public unsafe Vector3 GetNormal(int i)
		{
			return this.GetContact(i)->normal;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00005D4E File Offset: 0x00003F4E
		public unsafe void SetNormal(int i, Vector3 normal)
		{
			this.GetContact(i)->normal = normal;
			ModifiableContactPatch* contactPatch = this.GetContactPatch();
			contactPatch->internalFlags = contactPatch->internalFlags | 64;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00005D70 File Offset: 0x00003F70
		public unsafe float GetSeparation(int i)
		{
			return this.GetContact(i)->separation;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00005D8E File Offset: 0x00003F8E
		public unsafe void SetSeparation(int i, float separation)
		{
			this.GetContact(i)->separation = separation;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00005DA0 File Offset: 0x00003FA0
		public unsafe Vector3 GetTargetVelocity(int i)
		{
			return this.GetContact(i)->targetVelocity;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00005DBE File Offset: 0x00003FBE
		public unsafe void SetTargetVelocity(int i, Vector3 velocity)
		{
			this.GetContact(i)->targetVelocity = velocity;
			ModifiableContactPatch* contactPatch = this.GetContactPatch();
			contactPatch->internalFlags = contactPatch->internalFlags | 16;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00005DE0 File Offset: 0x00003FE0
		public unsafe float GetBounciness(int i)
		{
			return this.GetContact(i)->restitution;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00005DFE File Offset: 0x00003FFE
		public unsafe void SetBounciness(int i, float bounciness)
		{
			this.GetContact(i)->restitution = bounciness;
			ModifiableContactPatch* contactPatch = this.GetContactPatch();
			contactPatch->internalFlags = contactPatch->internalFlags | 64;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00005E20 File Offset: 0x00004020
		public unsafe float GetStaticFriction(int i)
		{
			return this.GetContact(i)->staticFriction;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00005E3E File Offset: 0x0000403E
		public unsafe void SetStaticFriction(int i, float staticFriction)
		{
			this.GetContact(i)->staticFriction = staticFriction;
			ModifiableContactPatch* contactPatch = this.GetContactPatch();
			contactPatch->internalFlags = contactPatch->internalFlags | 64;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00005E60 File Offset: 0x00004060
		public unsafe float GetDynamicFriction(int i)
		{
			return this.GetContact(i)->dynamicFriction;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00005E7E File Offset: 0x0000407E
		public unsafe void SetDynamicFriction(int i, float dynamicFriction)
		{
			this.GetContact(i)->dynamicFriction = dynamicFriction;
			ModifiableContactPatch* contactPatch = this.GetContactPatch();
			contactPatch->internalFlags = contactPatch->internalFlags | 64;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00005EA0 File Offset: 0x000040A0
		public unsafe float GetMaxImpulse(int i)
		{
			return this.GetContact(i)->maxImpulse;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00005EBE File Offset: 0x000040BE
		public unsafe void SetMaxImpulse(int i, float value)
		{
			this.GetContact(i)->maxImpulse = value;
			ModifiableContactPatch* contactPatch = this.GetContactPatch();
			contactPatch->internalFlags = contactPatch->internalFlags | 32;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00005EE0 File Offset: 0x000040E0
		public void IgnoreContact(int i)
		{
			this.SetMaxImpulse(i, 0f);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00005EF0 File Offset: 0x000040F0
		public unsafe uint GetFaceIndex(int i)
		{
			bool flag = (this.GetContactPatch()->internalFlags & 1) > 0;
			uint num2;
			if (flag)
			{
				IntPtr intPtr;
				intPtr..ctor(this.contacts.ToInt64() + (long)(this.numContacts * sizeof(ModifiableContact)) + (long)((this.numContacts + i) * 4));
				uint num = *(uint*)(void*)intPtr;
				num2 = ModifiableContactPair.TranslateTriangleIndex(this.otherShape, num);
			}
			else
			{
				num2 = uint.MaxValue;
			}
			return num2;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00005F5C File Offset: 0x0000415C
		public unsafe ModifiableContact* GetContact(int index)
		{
			IntPtr intPtr;
			intPtr..ctor(this.contacts.ToInt64() + (long)(index * sizeof(ModifiableContact)));
			return (ModifiableContact*)(void*)intPtr;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00005F90 File Offset: 0x00004190
		public unsafe ModifiableContactPatch* GetContactPatch()
		{
			IntPtr intPtr;
			intPtr..ctor(this.contacts.ToInt64() - (long)(this.numContacts * sizeof(ModifiableContactPatch)));
			return (ModifiableContactPatch*)(void*)intPtr;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00005FC9 File Offset: 0x000041C9
		public static int ResolveColliderInstanceID(IntPtr shapePtr)
		{
			return ModifiableContactPair.ResolveColliderInstanceIDDelegateField(shapePtr);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00005FD9 File Offset: 0x000041D9
		public static int ResolveBodyInstanceID(IntPtr actorPtr)
		{
			return ModifiableContactPair.ResolveBodyInstanceIDDelegateField(actorPtr);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00005FE9 File Offset: 0x000041E9
		public static uint TranslateTriangleIndex(IntPtr shapePtr, uint rawIndex)
		{
			return ModifiableContactPair.TranslateTriangleIndexDelegateField(shapePtr, rawIndex);
		}

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_actor;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeFieldInfoPtr_otherActor;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeFieldInfoPtr_shape;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeFieldInfoPtr_otherShape;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr_rotation;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_otherRotation;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_otherPosition;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_numContacts;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_contacts;

		// Token: 0x04000089 RID: 137
		[FieldOffset(0)]
		public IntPtr actor;

		// Token: 0x0400008A RID: 138
		[FieldOffset(8)]
		public IntPtr otherActor;

		// Token: 0x0400008B RID: 139
		[FieldOffset(16)]
		public IntPtr shape;

		// Token: 0x0400008C RID: 140
		[FieldOffset(24)]
		public IntPtr otherShape;

		// Token: 0x0400008D RID: 141
		[FieldOffset(32)]
		public Quaternion rotation;

		// Token: 0x0400008E RID: 142
		[FieldOffset(48)]
		public Vector3 position;

		// Token: 0x0400008F RID: 143
		[FieldOffset(60)]
		public Quaternion otherRotation;

		// Token: 0x04000090 RID: 144
		[FieldOffset(76)]
		public Vector3 otherPosition;

		// Token: 0x04000091 RID: 145
		[FieldOffset(88)]
		public int numContacts;

		// Token: 0x04000092 RID: 146
		[FieldOffset(96)]
		public IntPtr contacts;

		// Token: 0x04000093 RID: 147
		private static readonly ModifiableContactPair.ResolveColliderInstanceIDDelegate ResolveColliderInstanceIDDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly ModifiableContactPair.ResolveBodyInstanceIDDelegate ResolveBodyInstanceIDDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly ModifiableContactPair.TranslateTriangleIndexDelegate TranslateTriangleIndexDelegateField;

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x060001BA RID: 442
		private delegate int ResolveColliderInstanceIDDelegate(IntPtr shapePtr);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x060001BC RID: 444
		private delegate int ResolveBodyInstanceIDDelegate(IntPtr actorPtr);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x060001BE RID: 446
		private delegate uint TranslateTriangleIndexDelegate(IntPtr shapePtr, uint rawIndex);
	}
}
