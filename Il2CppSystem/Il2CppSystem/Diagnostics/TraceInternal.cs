using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200010F RID: 271
	public static class TraceInternal : Object
	{
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x0004BAA8 File Offset: 0x00049CA8
		public unsafe static TraceListenerCollection Listeners
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 579198, RefRangeEnd = 579231, XrefRangeStart = 579155, XrefRangeEnd = 579198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_get_Listeners_Public_Static_get_TraceListenerCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TraceListenerCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0004BAF0 File Offset: 0x00049CF0
		public unsafe static string AppName
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 579251, RefRangeEnd = 579257, XrefRangeStart = 579231, XrefRangeEnd = 579251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_get_AppName_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x0004BB2C File Offset: 0x00049D2C
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x0004BB70 File Offset: 0x00049D70
		public unsafe static bool AutoFlush
		{
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 579262, RefRangeEnd = 579286, XrefRangeStart = 579257, XrefRangeEnd = 579262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_get_AutoFlush_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579286, XrefRangeEnd = 579291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_set_AutoFlush_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x0004BBB8 File Offset: 0x00049DB8
		// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x0004BBFC File Offset: 0x00049DFC
		public unsafe static bool UseGlobalLock
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 579296, RefRangeEnd = 579303, XrefRangeStart = 579291, XrefRangeEnd = 579296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_get_UseGlobalLock_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579303, XrefRangeEnd = 579308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_set_UseGlobalLock_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x0004BC44 File Offset: 0x00049E44
		// (set) Token: 0x06000EAB RID: 3755 RVA: 0x0004BC88 File Offset: 0x00049E88
		public unsafe static int IndentLevel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579308, XrefRangeEnd = 579313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_get_IndentLevel_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 579357, RefRangeEnd = 579359, XrefRangeStart = 579313, XrefRangeEnd = 579357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_set_IndentLevel_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x0004BCD0 File Offset: 0x00049ED0
		// (set) Token: 0x06000EAD RID: 3757 RVA: 0x0004BD14 File Offset: 0x00049F14
		public unsafe static int IndentSize
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 579364, RefRangeEnd = 579368, XrefRangeStart = 579359, XrefRangeEnd = 579364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_get_IndentSize_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579368, XrefRangeEnd = 579372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_set_IndentSize_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0004BD5C File Offset: 0x00049F5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 579416, RefRangeEnd = 579419, XrefRangeStart = 579372, XrefRangeEnd = 579416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetIndentSize(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_SetIndentSize_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0004BDA4 File Offset: 0x00049FA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 579465, RefRangeEnd = 579467, XrefRangeStart = 579419, XrefRangeEnd = 579465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Indent()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Indent_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x0004BDD8 File Offset: 0x00049FD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 579513, RefRangeEnd = 579515, XrefRangeStart = 579467, XrefRangeEnd = 579513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unindent()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Unindent_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0004BE0C File Offset: 0x0004A00C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 579582, RefRangeEnd = 579584, XrefRangeStart = 579515, XrefRangeEnd = 579582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Flush()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Flush_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0004BE40 File Offset: 0x0004A040
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 579619, RefRangeEnd = 579621, XrefRangeStart = 579584, XrefRangeEnd = 579619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Close()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Close_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0004BE74 File Offset: 0x0004A074
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 579627, RefRangeEnd = 579629, XrefRangeStart = 579621, XrefRangeEnd = 579627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Assert(bool condition)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0004BEBC File Offset: 0x0004A0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579629, XrefRangeEnd = 579633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Assert(bool condition, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0004BF1C File Offset: 0x0004A11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 579633, XrefRangeEnd = 579637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Assert(bool condition, string message, string detailMessage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(detailMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0004BF94 File Offset: 0x0004A194
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 579713, RefRangeEnd = 579719, XrefRangeStart = 579637, XrefRangeEnd = 579713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Fail(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Fail_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0004BFE0 File Offset: 0x0004A1E0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 579795, RefRangeEnd = 579801, XrefRangeStart = 579719, XrefRangeEnd = 579795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Fail(string message, string detailMessage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(detailMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Fail_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0004C044 File Offset: 0x0004A244
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeSettings()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_InitializeSettings_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0004C078 File Offset: 0x0004A278
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 579817, RefRangeEnd = 579818, XrefRangeStart = 579801, XrefRangeEnd = 579817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Refresh()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Refresh_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0004C0AC File Offset: 0x0004A2AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 579972, RefRangeEnd = 579978, XrefRangeStart = 579818, XrefRangeEnd = 579972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceEvent(TraceEventType eventType, int id, string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_TraceEvent_Public_Static_Void_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0004C14C File Offset: 0x0004A34C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580054, RefRangeEnd = 580059, XrefRangeStart = 579978, XrefRangeEnd = 580054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0004C198 File Offset: 0x0004A398
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580135, RefRangeEnd = 580140, XrefRangeStart = 580059, XrefRangeEnd = 580135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0004C1E4 File Offset: 0x0004A3E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580216, RefRangeEnd = 580221, XrefRangeStart = 580140, XrefRangeEnd = 580216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(string message, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0004C248 File Offset: 0x0004A448
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580297, RefRangeEnd = 580302, XrefRangeStart = 580221, XrefRangeEnd = 580297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(Object value, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0004C2AC File Offset: 0x0004A4AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 580378, RefRangeEnd = 580386, XrefRangeStart = 580302, XrefRangeEnd = 580378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLine(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0004C2F8 File Offset: 0x0004A4F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580462, RefRangeEnd = 580467, XrefRangeStart = 580386, XrefRangeEnd = 580462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLine(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0004C344 File Offset: 0x0004A544
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580543, RefRangeEnd = 580548, XrefRangeStart = 580467, XrefRangeEnd = 580543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLine(string message, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0004C3A8 File Offset: 0x0004A5A8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 580624, RefRangeEnd = 580629, XrefRangeStart = 580548, XrefRangeEnd = 580624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLine(Object value, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0004C40C File Offset: 0x0004A60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580629, XrefRangeEnd = 580633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteIf(bool condition, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0004C46C File Offset: 0x0004A66C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580633, XrefRangeEnd = 580637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteIf(bool condition, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0004C4CC File Offset: 0x0004A6CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580637, XrefRangeEnd = 580641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteIf(bool condition, string message, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0004C544 File Offset: 0x0004A744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580641, XrefRangeEnd = 580645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteIf(bool condition, Object value, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0004C5BC File Offset: 0x0004A7BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580645, XrefRangeEnd = 580649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLineIf(bool condition, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0004C61C File Offset: 0x0004A81C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580649, XrefRangeEnd = 580653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLineIf(bool condition, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0004C67C File Offset: 0x0004A87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580653, XrefRangeEnd = 580657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLineIf(bool condition, string message, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0004C6F4 File Offset: 0x0004A8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 580657, XrefRangeEnd = 580661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLineIf(bool condition, Object value, string category)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref condition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x0004C769 File Offset: 0x0004A969
		public static void TraceEvent(TraceEventType eventType, int id, string format, params Object[] args)
		{
			TraceInternal.TraceEvent(eventType, id, format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x0004C788 File Offset: 0x0004A988
		// Note: this type is marked as 'beforefieldinit'.
		static TraceInternal()
		{
			Il2CppClassPointerStore<TraceInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "TraceInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr);
			TraceInternal.NativeFieldInfoPtr_appName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "appName");
			TraceInternal.NativeFieldInfoPtr_listeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "listeners");
			TraceInternal.NativeFieldInfoPtr_autoFlush = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "autoFlush");
			TraceInternal.NativeFieldInfoPtr_useGlobalLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "useGlobalLock");
			TraceInternal.NativeFieldInfoPtr_indentLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "indentLevel");
			TraceInternal.NativeFieldInfoPtr_indentSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "indentSize");
			TraceInternal.NativeFieldInfoPtr_critSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, "critSec");
			TraceInternal.NativeMethodInfoPtr_get_Listeners_Public_Static_get_TraceListenerCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665104);
			TraceInternal.NativeMethodInfoPtr_get_AppName_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665105);
			TraceInternal.NativeMethodInfoPtr_get_AutoFlush_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665106);
			TraceInternal.NativeMethodInfoPtr_set_AutoFlush_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665107);
			TraceInternal.NativeMethodInfoPtr_get_UseGlobalLock_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665108);
			TraceInternal.NativeMethodInfoPtr_set_UseGlobalLock_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665109);
			TraceInternal.NativeMethodInfoPtr_get_IndentLevel_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665110);
			TraceInternal.NativeMethodInfoPtr_set_IndentLevel_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665111);
			TraceInternal.NativeMethodInfoPtr_get_IndentSize_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665112);
			TraceInternal.NativeMethodInfoPtr_set_IndentSize_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665113);
			TraceInternal.NativeMethodInfoPtr_SetIndentSize_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665114);
			TraceInternal.NativeMethodInfoPtr_Indent_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665115);
			TraceInternal.NativeMethodInfoPtr_Unindent_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665116);
			TraceInternal.NativeMethodInfoPtr_Flush_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665117);
			TraceInternal.NativeMethodInfoPtr_Close_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665118);
			TraceInternal.NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665119);
			TraceInternal.NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665120);
			TraceInternal.NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665121);
			TraceInternal.NativeMethodInfoPtr_Fail_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665122);
			TraceInternal.NativeMethodInfoPtr_Fail_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665123);
			TraceInternal.NativeMethodInfoPtr_InitializeSettings_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665124);
			TraceInternal.NativeMethodInfoPtr_Refresh_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665125);
			TraceInternal.NativeMethodInfoPtr_TraceEvent_Public_Static_Void_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665126);
			TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665127);
			TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665128);
			TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665129);
			TraceInternal.NativeMethodInfoPtr_Write_Public_Static_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665130);
			TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665131);
			TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665132);
			TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665133);
			TraceInternal.NativeMethodInfoPtr_WriteLine_Public_Static_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665134);
			TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665135);
			TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665136);
			TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665137);
			TraceInternal.NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665138);
			TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665139);
			TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665140);
			TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665141);
			TraceInternal.NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceInternal>.NativeClassPtr, 100665142);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0000257C File Offset: 0x0000077C
		public TraceInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0004CB50 File Offset: 0x0004AD50
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x0004CB70 File Offset: 0x0004AD70
		public unsafe static string appName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_appName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_appName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0004CB88 File Offset: 0x0004AD88
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x0004CBB3 File Offset: 0x0004ADB3
		public unsafe static TraceListenerCollection listeners
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_listeners, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TraceListenerCollection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_listeners, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0004CBC8 File Offset: 0x0004ADC8
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x0004CBE6 File Offset: 0x0004ADE6
		public unsafe static bool autoFlush
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_autoFlush, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_autoFlush, (void*)(&value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0004CBF8 File Offset: 0x0004ADF8
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0004CC16 File Offset: 0x0004AE16
		public unsafe static bool useGlobalLock
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_useGlobalLock, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_useGlobalLock, (void*)(&value));
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0004CC28 File Offset: 0x0004AE28
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0004CC46 File Offset: 0x0004AE46
		public unsafe static int indentLevel
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_indentLevel, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_indentLevel, (void*)(&value));
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0004CC58 File Offset: 0x0004AE58
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x0004CC76 File Offset: 0x0004AE76
		public unsafe static int indentSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_indentSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_indentSize, (void*)(&value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0004CC88 File Offset: 0x0004AE88
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x0004CCB3 File Offset: 0x0004AEB3
		public unsafe static Object critSec
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TraceInternal.NativeFieldInfoPtr_critSec, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TraceInternal.NativeFieldInfoPtr_critSec, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeFieldInfoPtr_appName;

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeFieldInfoPtr_listeners;

		// Token: 0x04000B76 RID: 2934
		private static readonly IntPtr NativeFieldInfoPtr_autoFlush;

		// Token: 0x04000B77 RID: 2935
		private static readonly IntPtr NativeFieldInfoPtr_useGlobalLock;

		// Token: 0x04000B78 RID: 2936
		private static readonly IntPtr NativeFieldInfoPtr_indentLevel;

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeFieldInfoPtr_indentSize;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeFieldInfoPtr_critSec;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeMethodInfoPtr_get_Listeners_Public_Static_get_TraceListenerCollection_0;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeMethodInfoPtr_get_AppName_Internal_Static_get_String_0;

		// Token: 0x04000B7D RID: 2941
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoFlush_Public_Static_get_Boolean_0;

		// Token: 0x04000B7E RID: 2942
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoFlush_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000B7F RID: 2943
		private static readonly IntPtr NativeMethodInfoPtr_get_UseGlobalLock_Public_Static_get_Boolean_0;

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeMethodInfoPtr_set_UseGlobalLock_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeMethodInfoPtr_get_IndentLevel_Public_Static_get_Int32_0;

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeMethodInfoPtr_set_IndentLevel_Public_Static_set_Void_Int32_0;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeMethodInfoPtr_get_IndentSize_Public_Static_get_Int32_0;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_set_IndentSize_Public_Static_set_Void_Int32_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr_SetIndentSize_Private_Static_Void_Int32_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr_Indent_Public_Static_Void_0;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeMethodInfoPtr_Unindent_Public_Static_Void_0;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Static_Void_0;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Static_Void_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_String_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_Assert_Public_Static_Void_Boolean_String_String_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_Fail_Public_Static_Void_String_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_Fail_Public_Static_Void_String_String_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSettings_Private_Static_Void_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Internal_Static_Void_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_TraceEvent_Public_Static_Void_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_String_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_Object_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_String_String_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_Object_String_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Static_Void_Object_0;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_String_0;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Static_Void_Object_String_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_String_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_Object_0;

		// Token: 0x04000B9C RID: 2972
		private static readonly IntPtr NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_String_String_0;

		// Token: 0x04000B9D RID: 2973
		private static readonly IntPtr NativeMethodInfoPtr_WriteIf_Public_Static_Void_Boolean_Object_String_0;

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_String_0;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_Object_0;

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_String_String_0;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeMethodInfoPtr_WriteLineIf_Public_Static_Void_Boolean_Object_String_0;
	}
}
