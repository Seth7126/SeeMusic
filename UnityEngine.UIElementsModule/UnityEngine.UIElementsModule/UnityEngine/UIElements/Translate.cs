using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200028E RID: 654
	[StructLayout(2)]
	public struct Translate
	{
		// Token: 0x0600231E RID: 8990 RVA: 0x000A5CE0 File Offset: 0x000A3EE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 661431, RefRangeEnd = 661435, XrefRangeStart = 661431, XrefRangeEnd = 661431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Translate(Length x, Length y, float z)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr__ctor_Public_Void_Length_Length_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x000A5D4C File Offset: 0x000A3F4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661435, RefRangeEnd = 661436, XrefRangeStart = 661435, XrefRangeEnd = 661435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Translate None()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_None_Public_Static_Translate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002320 RID: 8992 RVA: 0x000A5D90 File Offset: 0x000A3F90
		// (set) Token: 0x06002321 RID: 8993 RVA: 0x000A5DD4 File Offset: 0x000A3FD4
		public unsafe Length x
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_get_x_Public_get_Length_0, ref this, (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_set_x_Public_set_Void_Length_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002322 RID: 8994 RVA: 0x000A5E1C File Offset: 0x000A401C
		// (set) Token: 0x06002323 RID: 8995 RVA: 0x000A5E60 File Offset: 0x000A4060
		public unsafe Length y
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_get_y_Public_get_Length_0, ref this, (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_set_y_Public_set_Void_Length_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002324 RID: 8996 RVA: 0x000A5EA8 File Offset: 0x000A40A8
		// (set) Token: 0x0600232D RID: 9005 RVA: 0x000A627E File Offset: 0x000A447E
		public unsafe float z
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_get_z_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Z = value;
			}
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x000A5EEC File Offset: 0x000A40EC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 661436, RefRangeEnd = 661443, XrefRangeStart = 661436, XrefRangeEnd = 661436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Translate lhs, Translate rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Translate_Translate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x000A5F54 File Offset: 0x000A4154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 661444, RefRangeEnd = 661446, XrefRangeStart = 661443, XrefRangeEnd = 661444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Translate lhs, Translate rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Translate_Translate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000A5FBC File Offset: 0x000A41BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661446, XrefRangeEnd = 661447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Translate other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Translate_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000A6010 File Offset: 0x000A4210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661447, XrefRangeEnd = 661451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000A6068 File Offset: 0x000A4268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 661391, RefRangeEnd = 661393, XrefRangeStart = 661391, XrefRangeEnd = 661393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000A60AC File Offset: 0x000A42AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661451, XrefRangeEnd = 661489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Translate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000A60E8 File Offset: 0x000A42E8
		// Note: this type is marked as 'beforefieldinit'.
		static Translate()
		{
			Il2CppClassPointerStore<Translate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Translate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Translate>.NativeClassPtr);
			Translate.NativeFieldInfoPtr_m_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Translate>.NativeClassPtr, "m_X");
			Translate.NativeFieldInfoPtr_m_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Translate>.NativeClassPtr, "m_Y");
			Translate.NativeFieldInfoPtr_m_Z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Translate>.NativeClassPtr, "m_Z");
			Translate.NativeFieldInfoPtr_m_isNone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Translate>.NativeClassPtr, "m_isNone");
			Translate.NativeMethodInfoPtr__ctor_Public_Void_Length_Length_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667428);
			Translate.NativeMethodInfoPtr_None_Public_Static_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667429);
			Translate.NativeMethodInfoPtr_get_x_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667430);
			Translate.NativeMethodInfoPtr_set_x_Public_set_Void_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667431);
			Translate.NativeMethodInfoPtr_get_y_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667432);
			Translate.NativeMethodInfoPtr_set_y_Public_set_Void_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667433);
			Translate.NativeMethodInfoPtr_get_z_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667434);
			Translate.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Translate_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667435);
			Translate.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Translate_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667436);
			Translate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667437);
			Translate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667438);
			Translate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667439);
			Translate.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Translate>.NativeClassPtr, 100667440);
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000A626C File Offset: 0x000A446C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Translate>.NativeClassPtr, ref this));
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000A6287 File Offset: 0x000A4487
		public bool IsNone()
		{
			return this.m_isNone;
		}

		// Token: 0x0400185B RID: 6235
		private static readonly IntPtr NativeFieldInfoPtr_m_X;

		// Token: 0x0400185C RID: 6236
		private static readonly IntPtr NativeFieldInfoPtr_m_Y;

		// Token: 0x0400185D RID: 6237
		private static readonly IntPtr NativeFieldInfoPtr_m_Z;

		// Token: 0x0400185E RID: 6238
		private static readonly IntPtr NativeFieldInfoPtr_m_isNone;

		// Token: 0x0400185F RID: 6239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Length_Length_Single_0;

		// Token: 0x04001860 RID: 6240
		private static readonly IntPtr NativeMethodInfoPtr_None_Public_Static_Translate_0;

		// Token: 0x04001861 RID: 6241
		private static readonly IntPtr NativeMethodInfoPtr_get_x_Public_get_Length_0;

		// Token: 0x04001862 RID: 6242
		private static readonly IntPtr NativeMethodInfoPtr_set_x_Public_set_Void_Length_0;

		// Token: 0x04001863 RID: 6243
		private static readonly IntPtr NativeMethodInfoPtr_get_y_Public_get_Length_0;

		// Token: 0x04001864 RID: 6244
		private static readonly IntPtr NativeMethodInfoPtr_set_y_Public_set_Void_Length_0;

		// Token: 0x04001865 RID: 6245
		private static readonly IntPtr NativeMethodInfoPtr_get_z_Public_get_Single_0;

		// Token: 0x04001866 RID: 6246
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Translate_Translate_0;

		// Token: 0x04001867 RID: 6247
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Translate_Translate_0;

		// Token: 0x04001868 RID: 6248
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Translate_0;

		// Token: 0x04001869 RID: 6249
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400186A RID: 6250
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400186B RID: 6251
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400186C RID: 6252
		[FieldOffset(0)]
		public Length m_X;

		// Token: 0x0400186D RID: 6253
		[FieldOffset(8)]
		public Length m_Y;

		// Token: 0x0400186E RID: 6254
		[FieldOffset(16)]
		public float m_Z;

		// Token: 0x0400186F RID: 6255
		[FieldOffset(20)]
		[MarshalAs(4)]
		public bool m_isNone;
	}
}
