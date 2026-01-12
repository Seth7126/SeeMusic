using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000295 RID: 661
	[StructLayout(2)]
	public struct TransformData
	{
		// Token: 0x060023E3 RID: 9187 RVA: 0x000AA3B8 File Offset: 0x000A85B8
		[CallerCount(0)]
		public unsafe TransformData Copy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_TransformData_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x000AA3FC File Offset: 0x000A85FC
		[CallerCount(0)]
		public unsafe void CopyFrom(ref TransformData other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_TransformData_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000AA444 File Offset: 0x000A8644
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 661565, RefRangeEnd = 661567, XrefRangeStart = 661563, XrefRangeEnd = 661565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(TransformData lhs, TransformData rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransformData_TransformData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000AA4AC File Offset: 0x000A86AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661567, XrefRangeEnd = 661568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TransformData other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransformData_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000AA500 File Offset: 0x000A8700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661568, XrefRangeEnd = 661572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000AA558 File Offset: 0x000A8758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661572, XrefRangeEnd = 661582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x000AA59C File Offset: 0x000A879C
		// Note: this type is marked as 'beforefieldinit'.
		static TransformData()
		{
			Il2CppClassPointerStore<TransformData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransformData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransformData>.NativeClassPtr);
			TransformData.NativeFieldInfoPtr_rotate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformData>.NativeClassPtr, "rotate");
			TransformData.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformData>.NativeClassPtr, "scale");
			TransformData.NativeFieldInfoPtr_transformOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformData>.NativeClassPtr, "transformOrigin");
			TransformData.NativeFieldInfoPtr_translate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformData>.NativeClassPtr, "translate");
			TransformData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_TransformData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformData>.NativeClassPtr, 100667556);
			TransformData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_TransformData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformData>.NativeClassPtr, 100667557);
			TransformData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransformData_TransformData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformData>.NativeClassPtr, 100667558);
			TransformData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransformData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformData>.NativeClassPtr, 100667559);
			TransformData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformData>.NativeClassPtr, 100667560);
			TransformData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformData>.NativeClassPtr, 100667561);
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000AA694 File Offset: 0x000A8894
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TransformData>.NativeClassPtr, ref this));
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000AA6A8 File Offset: 0x000A88A8
		public static bool operator !=(TransformData lhs, TransformData rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0400193D RID: 6461
		private static readonly IntPtr NativeFieldInfoPtr_rotate;

		// Token: 0x0400193E RID: 6462
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x0400193F RID: 6463
		private static readonly IntPtr NativeFieldInfoPtr_transformOrigin;

		// Token: 0x04001940 RID: 6464
		private static readonly IntPtr NativeFieldInfoPtr_translate;

		// Token: 0x04001941 RID: 6465
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_TransformData_0;

		// Token: 0x04001942 RID: 6466
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_TransformData_0;

		// Token: 0x04001943 RID: 6467
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransformData_TransformData_0;

		// Token: 0x04001944 RID: 6468
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransformData_0;

		// Token: 0x04001945 RID: 6469
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001946 RID: 6470
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001947 RID: 6471
		[FieldOffset(0)]
		public Rotate rotate;

		// Token: 0x04001948 RID: 6472
		[FieldOffset(24)]
		public Scale scale;

		// Token: 0x04001949 RID: 6473
		[FieldOffset(40)]
		public TransformOrigin transformOrigin;

		// Token: 0x0400194A RID: 6474
		[FieldOffset(60)]
		public Translate translate;
	}
}
