using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000543 RID: 1347
	[StructLayout(2)]
	public struct GCHandle
	{
		// Token: 0x060041F8 RID: 16888 RVA: 0x00165684 File Offset: 0x00163884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334724, XrefRangeEnd = 1334727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GCHandle(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr__ctor_Private_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x001656D0 File Offset: 0x001638D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334727, XrefRangeEnd = 1334730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GCHandle(Object value, GCHandleType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr__ctor_Internal_Void_Object_GCHandleType_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x060041FA RID: 16890 RVA: 0x00165730 File Offset: 0x00163930
		public unsafe bool IsAllocated
		{
			[CallerCount(102)]
			[CachedScanResults(RefRangeStart = 1334733, RefRangeEnd = 1334835, XrefRangeStart = 1334730, XrefRangeEnd = 1334733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_get_IsAllocated_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x00165774 File Offset: 0x00163974
		// (set) Token: 0x060041FC RID: 16892 RVA: 0x001657BC File Offset: 0x001639BC
		public unsafe Object Target
		{
			[CallerCount(39)]
			[CachedScanResults(RefRangeStart = 1334846, RefRangeEnd = 1334885, XrefRangeStart = 1334835, XrefRangeEnd = 1334846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_get_Target_Public_get_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1334886, RefRangeEnd = 1334892, XrefRangeStart = 1334885, XrefRangeEnd = 1334886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_set_Target_Public_set_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x00165808 File Offset: 0x00163A08
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 1334897, RefRangeEnd = 1334952, XrefRangeStart = 1334892, XrefRangeEnd = 1334897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr AddrOfPinnedObject()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_AddrOfPinnedObject_Public_IntPtr_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x0016584C File Offset: 0x00163A4C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1334955, RefRangeEnd = 1334965, XrefRangeStart = 1334952, XrefRangeEnd = 1334955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GCHandle Alloc(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_Alloc_Public_Static_GCHandle_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x001658A4 File Offset: 0x00163AA4
		[CallerCount(87)]
		[CachedScanResults(RefRangeStart = 1334968, RefRangeEnd = 1335055, XrefRangeStart = 1334965, XrefRangeEnd = 1334968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GCHandle Alloc(Object value, GCHandleType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_Alloc_Public_Static_GCHandle_Object_GCHandleType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x00165910 File Offset: 0x00163B10
		[CallerCount(81)]
		[CachedScanResults(RefRangeStart = 1335069, RefRangeEnd = 1335150, XrefRangeStart = 1335055, XrefRangeEnd = 1335069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Free()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_Free_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x00165944 File Offset: 0x00163B44
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator IntPtr(GCHandle value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_op_Explicit_Public_Static_IntPtr_GCHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x00165998 File Offset: 0x00163B98
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1335154, RefRangeEnd = 1335185, XrefRangeStart = 1335150, XrefRangeEnd = 1335154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator GCHandle(IntPtr value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_op_Explicit_Public_Static_GCHandle_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x001659EC File Offset: 0x00163BEC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 604808, RefRangeEnd = 604815, XrefRangeStart = 604808, XrefRangeEnd = 604815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckCurrentDomain(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_CheckCurrentDomain_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x00165A40 File Offset: 0x00163C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335185, XrefRangeEnd = 1335186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetTarget(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_GetTarget_Private_Static_Object_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004205 RID: 16901 RVA: 0x00165A9C File Offset: 0x00163C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335186, XrefRangeEnd = 1335187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetTargetHandle(Object obj, IntPtr handle, GCHandleType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_GetTargetHandle_Private_Static_IntPtr_Object_IntPtr_GCHandleType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004206 RID: 16902 RVA: 0x00165B1C File Offset: 0x00163D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335187, XrefRangeEnd = 1335188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeHandle(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_FreeHandle_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004207 RID: 16903 RVA: 0x00165B64 File Offset: 0x00163D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335188, XrefRangeEnd = 1335189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetAddrOfPinnedObject(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_GetAddrOfPinnedObject_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004208 RID: 16904 RVA: 0x00165BB8 File Offset: 0x00163DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335189, XrefRangeEnd = 1335190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(GCHandle a, GCHandle b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_GCHandle_GCHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004209 RID: 16905 RVA: 0x00165C20 File Offset: 0x00163E20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335191, RefRangeEnd = 1335193, XrefRangeStart = 1335190, XrefRangeEnd = 1335191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(GCHandle a, GCHandle b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_GCHandle_GCHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600420A RID: 16906 RVA: 0x00165C88 File Offset: 0x00163E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335193, XrefRangeEnd = 1335197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600420B RID: 16907 RVA: 0x00165CE0 File Offset: 0x00163EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600420C RID: 16908 RVA: 0x00165D24 File Offset: 0x00163F24
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1335154, RefRangeEnd = 1335185, XrefRangeStart = 1335154, XrefRangeEnd = 1335185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GCHandle FromIntPtr(IntPtr value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_FromIntPtr_Public_Static_GCHandle_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x00165D78 File Offset: 0x00163F78
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr ToIntPtr(GCHandle value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GCHandle.NativeMethodInfoPtr_ToIntPtr_Public_Static_IntPtr_GCHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x00165DCC File Offset: 0x00163FCC
		// Note: this type is marked as 'beforefieldinit'.
		static GCHandle()
		{
			Il2CppClassPointerStore<GCHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "GCHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GCHandle>.NativeClassPtr);
			GCHandle.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, "handle");
			GCHandle.NativeMethodInfoPtr__ctor_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672072);
			GCHandle.NativeMethodInfoPtr__ctor_Internal_Void_Object_GCHandleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672073);
			GCHandle.NativeMethodInfoPtr_get_IsAllocated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672074);
			GCHandle.NativeMethodInfoPtr_get_Target_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672075);
			GCHandle.NativeMethodInfoPtr_set_Target_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672076);
			GCHandle.NativeMethodInfoPtr_AddrOfPinnedObject_Public_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672077);
			GCHandle.NativeMethodInfoPtr_Alloc_Public_Static_GCHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672078);
			GCHandle.NativeMethodInfoPtr_Alloc_Public_Static_GCHandle_Object_GCHandleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672079);
			GCHandle.NativeMethodInfoPtr_Free_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672080);
			GCHandle.NativeMethodInfoPtr_op_Explicit_Public_Static_IntPtr_GCHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672081);
			GCHandle.NativeMethodInfoPtr_op_Explicit_Public_Static_GCHandle_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672082);
			GCHandle.NativeMethodInfoPtr_CheckCurrentDomain_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672083);
			GCHandle.NativeMethodInfoPtr_GetTarget_Private_Static_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672084);
			GCHandle.NativeMethodInfoPtr_GetTargetHandle_Private_Static_IntPtr_Object_IntPtr_GCHandleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672085);
			GCHandle.NativeMethodInfoPtr_FreeHandle_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672086);
			GCHandle.NativeMethodInfoPtr_GetAddrOfPinnedObject_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672087);
			GCHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_GCHandle_GCHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672088);
			GCHandle.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_GCHandle_GCHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672089);
			GCHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672090);
			GCHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672091);
			GCHandle.NativeMethodInfoPtr_FromIntPtr_Public_Static_GCHandle_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672092);
			GCHandle.NativeMethodInfoPtr_ToIntPtr_Public_Static_IntPtr_GCHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, 100672093);
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x00165FC8 File Offset: 0x001641C8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GCHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x04003774 RID: 14196
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04003775 RID: 14197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_0;

		// Token: 0x04003776 RID: 14198
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_GCHandleType_0;

		// Token: 0x04003777 RID: 14199
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAllocated_Public_get_Boolean_0;

		// Token: 0x04003778 RID: 14200
		private static readonly IntPtr NativeMethodInfoPtr_get_Target_Public_get_Object_0;

		// Token: 0x04003779 RID: 14201
		private static readonly IntPtr NativeMethodInfoPtr_set_Target_Public_set_Void_Object_0;

		// Token: 0x0400377A RID: 14202
		private static readonly IntPtr NativeMethodInfoPtr_AddrOfPinnedObject_Public_IntPtr_0;

		// Token: 0x0400377B RID: 14203
		private static readonly IntPtr NativeMethodInfoPtr_Alloc_Public_Static_GCHandle_Object_0;

		// Token: 0x0400377C RID: 14204
		private static readonly IntPtr NativeMethodInfoPtr_Alloc_Public_Static_GCHandle_Object_GCHandleType_0;

		// Token: 0x0400377D RID: 14205
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_0;

		// Token: 0x0400377E RID: 14206
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_IntPtr_GCHandle_0;

		// Token: 0x0400377F RID: 14207
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_GCHandle_IntPtr_0;

		// Token: 0x04003780 RID: 14208
		private static readonly IntPtr NativeMethodInfoPtr_CheckCurrentDomain_Private_Static_Boolean_IntPtr_0;

		// Token: 0x04003781 RID: 14209
		private static readonly IntPtr NativeMethodInfoPtr_GetTarget_Private_Static_Object_IntPtr_0;

		// Token: 0x04003782 RID: 14210
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetHandle_Private_Static_IntPtr_Object_IntPtr_GCHandleType_0;

		// Token: 0x04003783 RID: 14211
		private static readonly IntPtr NativeMethodInfoPtr_FreeHandle_Private_Static_Void_IntPtr_0;

		// Token: 0x04003784 RID: 14212
		private static readonly IntPtr NativeMethodInfoPtr_GetAddrOfPinnedObject_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04003785 RID: 14213
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_GCHandle_GCHandle_0;

		// Token: 0x04003786 RID: 14214
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_GCHandle_GCHandle_0;

		// Token: 0x04003787 RID: 14215
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04003788 RID: 14216
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04003789 RID: 14217
		private static readonly IntPtr NativeMethodInfoPtr_FromIntPtr_Public_Static_GCHandle_IntPtr_0;

		// Token: 0x0400378A RID: 14218
		private static readonly IntPtr NativeMethodInfoPtr_ToIntPtr_Public_Static_IntPtr_GCHandle_0;

		// Token: 0x0400378B RID: 14219
		[FieldOffset(0)]
		public IntPtr handle;
	}
}
