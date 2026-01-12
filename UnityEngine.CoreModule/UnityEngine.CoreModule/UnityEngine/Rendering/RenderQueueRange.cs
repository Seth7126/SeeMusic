using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008ED RID: 2285
	[StructLayout(2)]
	public struct RenderQueueRange
	{
		// Token: 0x06002F74 RID: 12148 RVA: 0x00098C7C File Offset: 0x00096E7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844015, RefRangeEnd = 844018, XrefRangeStart = 844015, XrefRangeEnd = 844015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderQueueRange(int lowerBound, int upperBound)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowerBound;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperBound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x00098CD4 File Offset: 0x00096ED4
		public unsafe static RenderQueueRange all
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844018, RefRangeEnd = 844019, XrefRangeStart = 844018, XrefRangeEnd = 844018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr_get_all_Public_Static_get_RenderQueueRange_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x00098D18 File Offset: 0x00096F18
		public unsafe static RenderQueueRange opaque
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 844019, RefRangeEnd = 844033, XrefRangeStart = 844019, XrefRangeEnd = 844019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr_get_opaque_Public_Static_get_RenderQueueRange_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x00098D5C File Offset: 0x00096F5C
		public unsafe static RenderQueueRange transparent
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844033, RefRangeEnd = 844035, XrefRangeStart = 844033, XrefRangeEnd = 844033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr_get_transparent_Public_Static_get_RenderQueueRange_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x00098DA0 File Offset: 0x00096FA0
		[CallerCount(0)]
		public unsafe bool Equals(RenderQueueRange other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderQueueRange_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x00098DF4 File Offset: 0x00096FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844035, XrefRangeEnd = 844040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x00098E4C File Offset: 0x0009704C
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderQueueRange.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x00098E90 File Offset: 0x00097090
		// Note: this type is marked as 'beforefieldinit'.
		static RenderQueueRange()
		{
			Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "RenderQueueRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr);
			RenderQueueRange.NativeFieldInfoPtr_m_LowerBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, "m_LowerBound");
			RenderQueueRange.NativeFieldInfoPtr_m_UpperBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, "m_UpperBound");
			RenderQueueRange.NativeFieldInfoPtr_k_MinimumBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, "k_MinimumBound");
			RenderQueueRange.NativeFieldInfoPtr_minimumBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, "minimumBound");
			RenderQueueRange.NativeFieldInfoPtr_k_MaximumBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, "k_MaximumBound");
			RenderQueueRange.NativeFieldInfoPtr_maximumBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, "maximumBound");
			RenderQueueRange.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666761);
			RenderQueueRange.NativeMethodInfoPtr_get_all_Public_Static_get_RenderQueueRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666762);
			RenderQueueRange.NativeMethodInfoPtr_get_opaque_Public_Static_get_RenderQueueRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666763);
			RenderQueueRange.NativeMethodInfoPtr_get_transparent_Public_Static_get_RenderQueueRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666764);
			RenderQueueRange.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderQueueRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666765);
			RenderQueueRange.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666766);
			RenderQueueRange.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, 100666767);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x00098FC4 File Offset: 0x000971C4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderQueueRange>.NativeClassPtr, ref this));
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06002F7D RID: 12157 RVA: 0x00098FD8 File Offset: 0x000971D8
		// (set) Token: 0x06002F7E RID: 12158 RVA: 0x00098FF6 File Offset: 0x000971F6
		public unsafe static int k_MinimumBound
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderQueueRange.NativeFieldInfoPtr_k_MinimumBound, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderQueueRange.NativeFieldInfoPtr_k_MinimumBound, (void*)(&value));
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x00099008 File Offset: 0x00097208
		// (set) Token: 0x06002F80 RID: 12160 RVA: 0x00099026 File Offset: 0x00097226
		public unsafe static int minimumBound
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderQueueRange.NativeFieldInfoPtr_minimumBound, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderQueueRange.NativeFieldInfoPtr_minimumBound, (void*)(&value));
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x00099038 File Offset: 0x00097238
		// (set) Token: 0x06002F82 RID: 12162 RVA: 0x00099056 File Offset: 0x00097256
		public unsafe static int k_MaximumBound
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderQueueRange.NativeFieldInfoPtr_k_MaximumBound, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderQueueRange.NativeFieldInfoPtr_k_MaximumBound, (void*)(&value));
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x00099068 File Offset: 0x00097268
		// (set) Token: 0x06002F84 RID: 12164 RVA: 0x00099086 File Offset: 0x00097286
		public unsafe static int maximumBound
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderQueueRange.NativeFieldInfoPtr_maximumBound, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderQueueRange.NativeFieldInfoPtr_maximumBound, (void*)(&value));
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x00099098 File Offset: 0x00097298
		// (set) Token: 0x06002F86 RID: 12166 RVA: 0x000990B0 File Offset: 0x000972B0
		public int lowerBound
		{
			get
			{
				return this.m_LowerBound;
			}
			set
			{
				bool flag = value < 0 || value > 5000;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("The lower bound must be at least {0} and at most {1}.", 0, 5000));
				}
				this.m_LowerBound = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x000990F8 File Offset: 0x000972F8
		// (set) Token: 0x06002F88 RID: 12168 RVA: 0x00099110 File Offset: 0x00097310
		public int upperBound
		{
			get
			{
				return this.m_UpperBound;
			}
			set
			{
				bool flag = value < 0 || value > 5000;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("The upper bound must be at least {0} and at most {1}.", 0, 5000));
				}
				this.m_UpperBound = value;
			}
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x00099158 File Offset: 0x00097358
		public static bool operator ==(RenderQueueRange left, RenderQueueRange right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00099174 File Offset: 0x00097374
		public static bool operator !=(RenderQueueRange left, RenderQueueRange right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001DBF RID: 7615
		private static readonly IntPtr NativeFieldInfoPtr_m_LowerBound;

		// Token: 0x04001DC0 RID: 7616
		private static readonly IntPtr NativeFieldInfoPtr_m_UpperBound;

		// Token: 0x04001DC1 RID: 7617
		private static readonly IntPtr NativeFieldInfoPtr_k_MinimumBound;

		// Token: 0x04001DC2 RID: 7618
		private static readonly IntPtr NativeFieldInfoPtr_minimumBound;

		// Token: 0x04001DC3 RID: 7619
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumBound;

		// Token: 0x04001DC4 RID: 7620
		private static readonly IntPtr NativeFieldInfoPtr_maximumBound;

		// Token: 0x04001DC5 RID: 7621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x04001DC6 RID: 7622
		private static readonly IntPtr NativeMethodInfoPtr_get_all_Public_Static_get_RenderQueueRange_0;

		// Token: 0x04001DC7 RID: 7623
		private static readonly IntPtr NativeMethodInfoPtr_get_opaque_Public_Static_get_RenderQueueRange_0;

		// Token: 0x04001DC8 RID: 7624
		private static readonly IntPtr NativeMethodInfoPtr_get_transparent_Public_Static_get_RenderQueueRange_0;

		// Token: 0x04001DC9 RID: 7625
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderQueueRange_0;

		// Token: 0x04001DCA RID: 7626
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001DCB RID: 7627
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001DCC RID: 7628
		[FieldOffset(0)]
		public int m_LowerBound;

		// Token: 0x04001DCD RID: 7629
		[FieldOffset(4)]
		public int m_UpperBound;
	}
}
