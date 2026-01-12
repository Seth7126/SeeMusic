using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200006D RID: 109
	public sealed class Operators : Object
	{
		// Token: 0x0600096F RID: 2415 RVA: 0x0003816C File Offset: 0x0003636C
		[CallerCount(0)]
		public unsafe static bool IsArithmetical(int op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_IsArithmetical_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000381C0 File Offset: 0x000363C0
		[CallerCount(0)]
		public unsafe static bool IsLogical(int op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_IsLogical_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00038214 File Offset: 0x00036414
		[CallerCount(0)]
		public unsafe static bool IsRelational(int op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_IsRelational_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00038268 File Offset: 0x00036468
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 695083, RefRangeEnd = 695086, XrefRangeStart = 695077, XrefRangeEnd = 695083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Priority(int op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_Priority_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000382BC File Offset: 0x000364BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 695092, RefRangeEnd = 695096, XrefRangeStart = 695086, XrefRangeEnd = 695092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(int op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operators.NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0003830C File Offset: 0x0003650C
		// Note: this type is marked as 'beforefieldinit'.
		static Operators()
		{
			Il2CppClassPointerStore<Operators>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "Operators");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Operators>.NativeClassPtr);
			Operators.NativeFieldInfoPtr_s_priority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators>.NativeClassPtr, "s_priority");
			Operators.NativeFieldInfoPtr_s_looks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operators>.NativeClassPtr, "s_looks");
			Operators.NativeMethodInfoPtr_IsArithmetical_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100664784);
			Operators.NativeMethodInfoPtr_IsLogical_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100664785);
			Operators.NativeMethodInfoPtr_IsRelational_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100664786);
			Operators.NativeMethodInfoPtr_Priority_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100664787);
			Operators.NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operators>.NativeClassPtr, 100664788);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000022B0 File Offset: 0x000004B0
		public Operators(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x000383C8 File Offset: 0x000365C8
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x000383F3 File Offset: 0x000365F3
		public unsafe static Il2CppStructArray<int> s_priority
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Operators.NativeFieldInfoPtr_s_priority, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Operators.NativeFieldInfoPtr_s_priority, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00038408 File Offset: 0x00036608
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x00038433 File Offset: 0x00036633
		public unsafe static Il2CppStringArray s_looks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Operators.NativeFieldInfoPtr_s_looks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Operators.NativeFieldInfoPtr_s_looks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeFieldInfoPtr_s_priority;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeFieldInfoPtr_s_looks;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeMethodInfoPtr_IsArithmetical_Internal_Static_Boolean_Int32_0;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeMethodInfoPtr_IsLogical_Internal_Static_Boolean_Int32_0;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeMethodInfoPtr_IsRelational_Internal_Static_Boolean_Int32_0;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeMethodInfoPtr_Priority_Internal_Static_Int32_Int32_0;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0;
	}
}
