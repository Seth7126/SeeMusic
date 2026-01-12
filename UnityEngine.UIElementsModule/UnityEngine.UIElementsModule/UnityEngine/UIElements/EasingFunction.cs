using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026E RID: 622
	[StructLayout(2)]
	public struct EasingFunction
	{
		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0009AD90 File Offset: 0x00098F90
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x0009B0FA File Offset: 0x000992FA
		public unsafe EasingMode mode
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_get_mode_Public_get_EasingMode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Mode = value;
			}
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x0009ADD4 File Offset: 0x00098FD4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EasingFunction(EasingMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr__ctor_Public_Void_EasingMode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0009AE1C File Offset: 0x0009901C
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 659101, RefRangeEnd = 659137, XrefRangeStart = 659101, XrefRangeEnd = 659101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator EasingFunction(EasingMode easingMode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref easingMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_op_Implicit_Public_Static_EasingFunction_EasingMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x0009AE70 File Offset: 0x00099070
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 654548, RefRangeEnd = 654552, XrefRangeStart = 654548, XrefRangeEnd = 654552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(EasingFunction lhs, EasingFunction rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_EasingFunction_EasingFunction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x0009AED8 File Offset: 0x000990D8
		[CallerCount(0)]
		public unsafe bool Equals(EasingFunction other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_EasingFunction_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x0009AF2C File Offset: 0x0009912C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659137, XrefRangeEnd = 659140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x0009AF84 File Offset: 0x00099184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659140, XrefRangeEnd = 659143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x0009AFC0 File Offset: 0x000991C0
		[CallerCount(217)]
		[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EasingFunction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x0009B004 File Offset: 0x00099204
		// Note: this type is marked as 'beforefieldinit'.
		static EasingFunction()
		{
			Il2CppClassPointerStore<EasingFunction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EasingFunction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr);
			EasingFunction.NativeFieldInfoPtr_m_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, "m_Mode");
			EasingFunction.NativeMethodInfoPtr_get_mode_Public_get_EasingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667119);
			EasingFunction.NativeMethodInfoPtr__ctor_Public_Void_EasingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667120);
			EasingFunction.NativeMethodInfoPtr_op_Implicit_Public_Static_EasingFunction_EasingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667121);
			EasingFunction.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_EasingFunction_EasingFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667122);
			EasingFunction.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_EasingFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667123);
			EasingFunction.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667124);
			EasingFunction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667125);
			EasingFunction.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, 100667126);
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x0009B0E8 File Offset: 0x000992E8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EasingFunction>.NativeClassPtr, ref this));
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x0009B104 File Offset: 0x00099304
		public static bool operator !=(EasingFunction lhs, EasingFunction rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040016B6 RID: 5814
		private static readonly IntPtr NativeFieldInfoPtr_m_Mode;

		// Token: 0x040016B7 RID: 5815
		private static readonly IntPtr NativeMethodInfoPtr_get_mode_Public_get_EasingMode_0;

		// Token: 0x040016B8 RID: 5816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EasingMode_0;

		// Token: 0x040016B9 RID: 5817
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_EasingFunction_EasingMode_0;

		// Token: 0x040016BA RID: 5818
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_EasingFunction_EasingFunction_0;

		// Token: 0x040016BB RID: 5819
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_EasingFunction_0;

		// Token: 0x040016BC RID: 5820
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040016BD RID: 5821
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040016BE RID: 5822
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040016BF RID: 5823
		[FieldOffset(0)]
		public EasingMode m_Mode;
	}
}
