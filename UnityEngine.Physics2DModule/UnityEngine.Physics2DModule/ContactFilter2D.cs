using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	[StructLayout(2)]
	public struct ContactFilter2D
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x00007DB0 File Offset: 0x00005FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177763, XrefRangeEnd = 1177765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckConsistency()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactFilter2D.NativeMethodInfoPtr_CheckConsistency_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00007DE4 File Offset: 0x00005FE4
		[CallerCount(0)]
		public unsafe void SetLayerMask(LayerMask layerMask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactFilter2D.NativeMethodInfoPtr_SetLayerMask_Public_Void_LayerMask_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00007E2C File Offset: 0x0000602C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177765, XrefRangeEnd = 1177767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDepth(float minDepth, float maxDepth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactFilter2D.NativeMethodInfoPtr_SetDepth_Public_Void_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00007E84 File Offset: 0x00006084
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1177775, RefRangeEnd = 1177781, XrefRangeStart = 1177767, XrefRangeEnd = 1177775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerMask;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDepth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactFilter2D.NativeMethodInfoPtr_CreateLegacyFilter_Internal_Static_ContactFilter2D_Int32_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00007F00 File Offset: 0x00006100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckConsistency_Injected(ref ContactFilter2D _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContactFilter2D.NativeMethodInfoPtr_CheckConsistency_Injected_Private_Static_Void_byref_ContactFilter2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00007F48 File Offset: 0x00006148
		// Note: this type is marked as 'beforefieldinit'.
		static ContactFilter2D()
		{
			Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "ContactFilter2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr);
			ContactFilter2D.NativeFieldInfoPtr_useTriggers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "useTriggers");
			ContactFilter2D.NativeFieldInfoPtr_useLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "useLayerMask");
			ContactFilter2D.NativeFieldInfoPtr_useDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "useDepth");
			ContactFilter2D.NativeFieldInfoPtr_useOutsideDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "useOutsideDepth");
			ContactFilter2D.NativeFieldInfoPtr_useNormalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "useNormalAngle");
			ContactFilter2D.NativeFieldInfoPtr_useOutsideNormalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "useOutsideNormalAngle");
			ContactFilter2D.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "layerMask");
			ContactFilter2D.NativeFieldInfoPtr_minDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "minDepth");
			ContactFilter2D.NativeFieldInfoPtr_maxDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "maxDepth");
			ContactFilter2D.NativeFieldInfoPtr_minNormalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "minNormalAngle");
			ContactFilter2D.NativeFieldInfoPtr_maxNormalAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, "maxNormalAngle");
			ContactFilter2D.NativeMethodInfoPtr_CheckConsistency_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, 100663336);
			ContactFilter2D.NativeMethodInfoPtr_SetLayerMask_Public_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, 100663337);
			ContactFilter2D.NativeMethodInfoPtr_SetDepth_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, 100663338);
			ContactFilter2D.NativeMethodInfoPtr_CreateLegacyFilter_Internal_Static_ContactFilter2D_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, 100663339);
			ContactFilter2D.NativeMethodInfoPtr_CheckConsistency_Injected_Private_Static_Void_byref_ContactFilter2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, 100663340);
			ContactFilter2D.IsFilteringNormalAngle_InjectedDelegateField = IL2CPP.ResolveICall<ContactFilter2D.IsFilteringNormalAngle_InjectedDelegate>("UnityEngine.ContactFilter2D::IsFilteringNormalAngle_Injected");
			ContactFilter2D.IsFilteringNormalAngleUsingAngle_InjectedDelegateField = IL2CPP.ResolveICall<ContactFilter2D.IsFilteringNormalAngleUsingAngle_InjectedDelegate>("UnityEngine.ContactFilter2D::IsFilteringNormalAngleUsingAngle_Injected");
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000080D6 File Offset: 0x000062D6
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ContactFilter2D>.NativeClassPtr, ref this));
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000080E8 File Offset: 0x000062E8
		public ContactFilter2D NoFilter()
		{
			this.useTriggers = true;
			this.useLayerMask = false;
			this.layerMask = -1;
			this.useDepth = false;
			this.useOutsideDepth = false;
			this.minDepth = float.NegativeInfinity;
			this.maxDepth = float.PositiveInfinity;
			this.useNormalAngle = false;
			this.useOutsideNormalAngle = false;
			this.minNormalAngle = 0f;
			this.maxNormalAngle = 359.9999f;
			return this;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00008162 File Offset: 0x00006362
		public void ClearLayerMask()
		{
			this.useLayerMask = false;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000816C File Offset: 0x0000636C
		public void ClearDepth()
		{
			this.useDepth = false;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00008176 File Offset: 0x00006376
		public void ClearNormalAngle()
		{
			this.useNormalAngle = false;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00008180 File Offset: 0x00006380
		public void SetNormalAngle(float minNormalAngle, float maxNormalAngle)
		{
			this.minNormalAngle = minNormalAngle;
			this.maxNormalAngle = maxNormalAngle;
			this.useNormalAngle = true;
			this.CheckConsistency();
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060002DC RID: 732 RVA: 0x000081A0 File Offset: 0x000063A0
		public bool isFiltering
		{
			get
			{
				return !this.useTriggers || this.useLayerMask || this.useDepth || this.useNormalAngle;
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000081D4 File Offset: 0x000063D4
		public bool IsFilteringTrigger(Collider2D collider)
		{
			return !this.useTriggers && collider.isTrigger;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000081F8 File Offset: 0x000063F8
		public bool IsFilteringLayerMask(GameObject obj)
		{
			return this.useLayerMask && (this.layerMask & (1 << obj.layer)) == 0;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00008230 File Offset: 0x00006430
		public bool IsFilteringDepth(GameObject obj)
		{
			bool flag = !this.useDepth;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.minDepth > this.maxDepth;
				if (flag3)
				{
					float num = this.minDepth;
					this.minDepth = this.maxDepth;
					this.maxDepth = num;
				}
				float z = obj.transform.position.z;
				bool flag4 = z < this.minDepth || z > this.maxDepth;
				bool flag5 = this.useOutsideDepth;
				if (flag5)
				{
					flag2 = !flag4;
				}
				else
				{
					flag2 = flag4;
				}
			}
			return flag2;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000082C0 File Offset: 0x000064C0
		public bool IsFilteringNormalAngle(Vector2 normal)
		{
			return ContactFilter2D.IsFilteringNormalAngle_Injected(ref this, ref normal);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000082CC File Offset: 0x000064CC
		public bool IsFilteringNormalAngle(float angle)
		{
			return this.IsFilteringNormalAngleUsingAngle(angle);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000082E5 File Offset: 0x000064E5
		public bool IsFilteringNormalAngleUsingAngle(float angle)
		{
			return ContactFilter2D.IsFilteringNormalAngleUsingAngle_Injected(ref this, angle);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000082EE File Offset: 0x000064EE
		public static bool IsFilteringNormalAngle_Injected(ref ContactFilter2D _unity_self, ref Vector2 normal)
		{
			return ContactFilter2D.IsFilteringNormalAngle_InjectedDelegateField(ref _unity_self, ref normal);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00008302 File Offset: 0x00006502
		public static bool IsFilteringNormalAngleUsingAngle_Injected(ref ContactFilter2D _unity_self, float angle)
		{
			return ContactFilter2D.IsFilteringNormalAngleUsingAngle_InjectedDelegateField(ref _unity_self, angle);
		}

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr_useTriggers;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_useLayerMask;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_useDepth;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_useOutsideDepth;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_useNormalAngle;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_useOutsideNormalAngle;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr_minDepth;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr_maxDepth;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr_minNormalAngle;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr_maxNormalAngle;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_CheckConsistency_Private_Void_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_SetLayerMask_Public_Void_LayerMask_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_SetDepth_Public_Void_Single_Single_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_CreateLegacyFilter_Internal_Static_ContactFilter2D_Int32_Single_Single_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_CheckConsistency_Injected_Private_Static_Void_byref_ContactFilter2D_0;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool useTriggers;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(1)]
		[MarshalAs(4)]
		public bool useLayerMask;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(2)]
		[MarshalAs(4)]
		public bool useDepth;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(3)]
		[MarshalAs(4)]
		public bool useOutsideDepth;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(4)]
		[MarshalAs(4)]
		public bool useNormalAngle;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(5)]
		[MarshalAs(4)]
		public bool useOutsideNormalAngle;

		// Token: 0x040000BA RID: 186
		[FieldOffset(8)]
		public LayerMask layerMask;

		// Token: 0x040000BB RID: 187
		[FieldOffset(12)]
		public float minDepth;

		// Token: 0x040000BC RID: 188
		[FieldOffset(16)]
		public float maxDepth;

		// Token: 0x040000BD RID: 189
		[FieldOffset(20)]
		public float minNormalAngle;

		// Token: 0x040000BE RID: 190
		[FieldOffset(24)]
		public float maxNormalAngle;

		// Token: 0x040000BF RID: 191
		public const float NormalAngleUpperLimit = 359.9999f;

		// Token: 0x040000C0 RID: 192
		private static readonly ContactFilter2D.IsFilteringNormalAngle_InjectedDelegate IsFilteringNormalAngle_InjectedDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly ContactFilter2D.IsFilteringNormalAngleUsingAngle_InjectedDelegate IsFilteringNormalAngleUsingAngle_InjectedDelegateField;

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x060002E6 RID: 742
		private delegate bool IsFilteringNormalAngle_InjectedDelegate(IntPtr _unity_self, IntPtr normal);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x060002E8 RID: 744
		private delegate bool IsFilteringNormalAngleUsingAngle_InjectedDelegate(IntPtr _unity_self, float angle);
	}
}
