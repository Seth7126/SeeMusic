using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200028D RID: 653
	[StructLayout(2)]
	public struct TransformOrigin
	{
		// Token: 0x0600230E RID: 8974 RVA: 0x000A574C File Offset: 0x000A394C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 661376, RefRangeEnd = 661380, XrefRangeStart = 661376, XrefRangeEnd = 661376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransformOrigin(Length x, Length y, float z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr__ctor_Public_Void_Length_Length_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x000A57B8 File Offset: 0x000A39B8
		[CallerCount(0)]
		public unsafe static TransformOrigin Initial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_Initial_Public_Static_TransformOrigin_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002310 RID: 8976 RVA: 0x000A57FC File Offset: 0x000A39FC
		// (set) Token: 0x06002311 RID: 8977 RVA: 0x000A5840 File Offset: 0x000A3A40
		public unsafe Length x
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_get_x_Public_get_Length_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_set_x_Public_set_Void_Length_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x000A5888 File Offset: 0x000A3A88
		// (set) Token: 0x06002313 RID: 8979 RVA: 0x000A58CC File Offset: 0x000A3ACC
		public unsafe Length y
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_get_y_Public_get_Length_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_set_y_Public_set_Void_Length_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002314 RID: 8980 RVA: 0x000A5914 File Offset: 0x000A3B14
		// (set) Token: 0x0600231D RID: 8989 RVA: 0x000A5CD6 File Offset: 0x000A3ED6
		public unsafe float z
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_get_z_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Z = value;
			}
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x000A5958 File Offset: 0x000A3B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661380, RefRangeEnd = 661381, XrefRangeStart = 661380, XrefRangeEnd = 661380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(TransformOrigin lhs, TransformOrigin rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransformOrigin_TransformOrigin_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x000A59C0 File Offset: 0x000A3BC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 661381, RefRangeEnd = 661383, XrefRangeStart = 661381, XrefRangeEnd = 661381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(TransformOrigin lhs, TransformOrigin rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TransformOrigin_TransformOrigin_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x000A5A28 File Offset: 0x000A3C28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661383, RefRangeEnd = 661384, XrefRangeStart = 661383, XrefRangeEnd = 661383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TransformOrigin other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransformOrigin_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x000A5A7C File Offset: 0x000A3C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661384, XrefRangeEnd = 661388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x000A5AD4 File Offset: 0x000A3CD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 661391, RefRangeEnd = 661393, XrefRangeStart = 661388, XrefRangeEnd = 661391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x000A5B18 File Offset: 0x000A3D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661393, XrefRangeEnd = 661431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformOrigin.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x000A5B54 File Offset: 0x000A3D54
		// Note: this type is marked as 'beforefieldinit'.
		static TransformOrigin()
		{
			Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransformOrigin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr);
			TransformOrigin.NativeFieldInfoPtr_m_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, "m_X");
			TransformOrigin.NativeFieldInfoPtr_m_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, "m_Y");
			TransformOrigin.NativeFieldInfoPtr_m_Z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, "m_Z");
			TransformOrigin.NativeMethodInfoPtr__ctor_Public_Void_Length_Length_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667415);
			TransformOrigin.NativeMethodInfoPtr_Initial_Public_Static_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667416);
			TransformOrigin.NativeMethodInfoPtr_get_x_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667417);
			TransformOrigin.NativeMethodInfoPtr_set_x_Public_set_Void_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667418);
			TransformOrigin.NativeMethodInfoPtr_get_y_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667419);
			TransformOrigin.NativeMethodInfoPtr_set_y_Public_set_Void_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667420);
			TransformOrigin.NativeMethodInfoPtr_get_z_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667421);
			TransformOrigin.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransformOrigin_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667422);
			TransformOrigin.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TransformOrigin_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667423);
			TransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667424);
			TransformOrigin.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667425);
			TransformOrigin.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667426);
			TransformOrigin.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, 100667427);
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000A5CC4 File Offset: 0x000A3EC4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TransformOrigin>.NativeClassPtr, ref this));
		}

		// Token: 0x04001848 RID: 6216
		private static readonly IntPtr NativeFieldInfoPtr_m_X;

		// Token: 0x04001849 RID: 6217
		private static readonly IntPtr NativeFieldInfoPtr_m_Y;

		// Token: 0x0400184A RID: 6218
		private static readonly IntPtr NativeFieldInfoPtr_m_Z;

		// Token: 0x0400184B RID: 6219
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Length_Length_Single_0;

		// Token: 0x0400184C RID: 6220
		private static readonly IntPtr NativeMethodInfoPtr_Initial_Public_Static_TransformOrigin_0;

		// Token: 0x0400184D RID: 6221
		private static readonly IntPtr NativeMethodInfoPtr_get_x_Public_get_Length_0;

		// Token: 0x0400184E RID: 6222
		private static readonly IntPtr NativeMethodInfoPtr_set_x_Public_set_Void_Length_0;

		// Token: 0x0400184F RID: 6223
		private static readonly IntPtr NativeMethodInfoPtr_get_y_Public_get_Length_0;

		// Token: 0x04001850 RID: 6224
		private static readonly IntPtr NativeMethodInfoPtr_set_y_Public_set_Void_Length_0;

		// Token: 0x04001851 RID: 6225
		private static readonly IntPtr NativeMethodInfoPtr_get_z_Public_get_Single_0;

		// Token: 0x04001852 RID: 6226
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransformOrigin_TransformOrigin_0;

		// Token: 0x04001853 RID: 6227
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TransformOrigin_TransformOrigin_0;

		// Token: 0x04001854 RID: 6228
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransformOrigin_0;

		// Token: 0x04001855 RID: 6229
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001856 RID: 6230
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001857 RID: 6231
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001858 RID: 6232
		[FieldOffset(0)]
		public Length m_X;

		// Token: 0x04001859 RID: 6233
		[FieldOffset(8)]
		public Length m_Y;

		// Token: 0x0400185A RID: 6234
		[FieldOffset(16)]
		public float m_Z;
	}
}
