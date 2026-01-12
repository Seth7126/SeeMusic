using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000081 RID: 129
	public class Collision2D : Object
	{
		// Token: 0x060002E9 RID: 745 RVA: 0x00008318 File Offset: 0x00006518
		// Note: this type is marked as 'beforefieldinit'.
		static Collision2D()
		{
			Il2CppClassPointerStore<Collision2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "Collision2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Collision2D>.NativeClassPtr);
			Collision2D.NativeFieldInfoPtr_m_Collider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_Collider");
			Collision2D.NativeFieldInfoPtr_m_OtherCollider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_OtherCollider");
			Collision2D.NativeFieldInfoPtr_m_Rigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_Rigidbody");
			Collision2D.NativeFieldInfoPtr_m_OtherRigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_OtherRigidbody");
			Collision2D.NativeFieldInfoPtr_m_RelativeVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_RelativeVelocity");
			Collision2D.NativeFieldInfoPtr_m_Enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_Enabled");
			Collision2D.NativeFieldInfoPtr_m_ContactCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_ContactCount");
			Collision2D.NativeFieldInfoPtr_m_ReusedContacts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_ReusedContacts");
			Collision2D.NativeFieldInfoPtr_m_LegacyContacts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collision2D>.NativeClassPtr, "m_LegacyContacts");
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00005214 File Offset: 0x00003414
		public Collision2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060002EB RID: 747 RVA: 0x000083FC File Offset: 0x000065FC
		// (set) Token: 0x060002EC RID: 748 RVA: 0x00008424 File Offset: 0x00006624
		public unsafe int m_Collider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_Collider);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_Collider)) = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00008448 File Offset: 0x00006648
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00008470 File Offset: 0x00006670
		public unsafe int m_OtherCollider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_OtherCollider);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_OtherCollider)) = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00008494 File Offset: 0x00006694
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x000084BC File Offset: 0x000066BC
		public unsafe int m_Rigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_Rigidbody);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_Rigidbody)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x000084E0 File Offset: 0x000066E0
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00008508 File Offset: 0x00006708
		public unsafe int m_OtherRigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_OtherRigidbody);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_OtherRigidbody)) = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000852C File Offset: 0x0000672C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00008554 File Offset: 0x00006754
		public unsafe Vector2 m_RelativeVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_RelativeVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_RelativeVelocity)) = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00008578 File Offset: 0x00006778
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x000085A0 File Offset: 0x000067A0
		public unsafe int m_Enabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_Enabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_Enabled)) = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x000085C4 File Offset: 0x000067C4
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x000085EC File Offset: 0x000067EC
		public unsafe int m_ContactCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_ContactCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_ContactCount)) = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00008610 File Offset: 0x00006810
		// (set) Token: 0x060002FA RID: 762 RVA: 0x00008644 File Offset: 0x00006844
		public unsafe Il2CppStructArray<ContactPoint2D> m_ReusedContacts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_ReusedContacts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ContactPoint2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_ReusedContacts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000866C File Offset: 0x0000686C
		// (set) Token: 0x060002FC RID: 764 RVA: 0x000086A0 File Offset: 0x000068A0
		public unsafe Il2CppStructArray<ContactPoint2D> m_LegacyContacts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_LegacyContacts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ContactPoint2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collision2D.NativeFieldInfoPtr_m_LegacyContacts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000086C8 File Offset: 0x000068C8
		public Il2CppStructArray<ContactPoint2D> GetContacts_Internal()
		{
			return (this.m_LegacyContacts == null) ? this.m_ReusedContacts : this.m_LegacyContacts;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060002FE RID: 766 RVA: 0x000086F0 File Offset: 0x000068F0
		public Collider2D collider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Collider).TryCast<Collider2D>();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00008714 File Offset: 0x00006914
		public Collider2D otherCollider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_OtherCollider).TryCast<Collider2D>();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00008738 File Offset: 0x00006938
		public Rigidbody2D rigidbody
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Rigidbody).TryCast<Rigidbody2D>();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000875C File Offset: 0x0000695C
		public Rigidbody2D otherRigidbody
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_OtherRigidbody).TryCast<Rigidbody2D>();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00008780 File Offset: 0x00006980
		public Transform transform
		{
			get
			{
				return (this.rigidbody != null) ? this.rigidbody.transform : this.collider.transform;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000303 RID: 771 RVA: 0x000087B8 File Offset: 0x000069B8
		public GameObject gameObject
		{
			get
			{
				return (this.rigidbody != null) ? this.rigidbody.gameObject : this.collider.gameObject;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000087F0 File Offset: 0x000069F0
		public Vector2 relativeVelocity
		{
			get
			{
				return this.m_RelativeVelocity;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00008808 File Offset: 0x00006A08
		public bool enabled
		{
			get
			{
				return this.m_Enabled == 1;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00008824 File Offset: 0x00006A24
		public Il2CppStructArray<ContactPoint2D> contacts
		{
			get
			{
				bool flag = this.m_LegacyContacts == null;
				if (flag)
				{
					this.m_LegacyContacts = new ContactPoint2D[this.m_ContactCount];
					Array.Copy(this.m_ReusedContacts, this.m_LegacyContacts, this.m_ContactCount);
				}
				return this.m_LegacyContacts;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00008874 File Offset: 0x00006A74
		public int contactCount
		{
			get
			{
				return this.m_ContactCount;
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000888C File Offset: 0x00006A8C
		public ContactPoint2D GetContact(int index)
		{
			bool flag = index < 0 || index >= this.m_ContactCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("Cannot get contact at index {0}. There are {1} contact(s).", index, this.m_ContactCount));
			}
			return this.GetContacts_Internal()[index];
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000088E4 File Offset: 0x00006AE4
		public int GetContacts(Il2CppStructArray<ContactPoint2D> contacts)
		{
			bool flag = contacts == null;
			if (flag)
			{
				throw new NullReferenceException("Cannot get contacts as the provided array is NULL.");
			}
			int num = Mathf.Min(this.m_ContactCount, contacts.Length);
			Array.Copy(this.GetContacts_Internal(), contacts, num);
			return num;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetContacts(List<ContactPoint2D> contacts)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr_m_Collider;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr_m_OtherCollider;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr_m_Rigidbody;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_m_OtherRigidbody;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_m_RelativeVelocity;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_m_Enabled;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_m_ContactCount;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_m_ReusedContacts;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr_m_LegacyContacts;
	}
}
