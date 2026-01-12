using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;

namespace Il2CppSystem
{
	// Token: 0x0200021B RID: 539
	public class TermInfoDriver : Object
	{
		// Token: 0x06001AAD RID: 6829 RVA: 0x000A1BC4 File Offset: 0x0009FDC4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1285827, RefRangeEnd = 1285831, XrefRangeStart = 1285813, XrefRangeEnd = 1285827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TryTermInfoDir(string dir, string term)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(term);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_TryTermInfoDir_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000A1C30 File Offset: 0x0009FE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285831, XrefRangeEnd = 1285850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SearchTerminfo(string term)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(term);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_SearchTerminfo_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000A1C84 File Offset: 0x0009FE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285850, XrefRangeEnd = 1285851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteConsole(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_WriteConsole_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000A1CE0 File Offset: 0x0009FEE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285939, RefRangeEnd = 1285940, XrefRangeStart = 1285851, XrefRangeEnd = 1285939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TermInfoDriver(string term)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(term);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x000A1D44 File Offset: 0x0009FF44
		public unsafe virtual bool Initialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_get_Initialized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000A1D94 File Offset: 0x0009FF94
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1286055, RefRangeEnd = 1286064, XrefRangeStart = 1285940, XrefRangeEnd = 1286055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000A1DD8 File Offset: 0x0009FFD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286064, XrefRangeEnd = 1286068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncrementX()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_IncrementX_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000A1E1C File Offset: 0x000A001C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286081, RefRangeEnd = 1286083, XrefRangeStart = 1286068, XrefRangeEnd = 1286081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSpecialKey(ConsoleKeyInfo key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_WriteSpecialKey_Public_Void_ConsoleKeyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000A1E70 File Offset: 0x000A0070
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286085, RefRangeEnd = 1286087, XrefRangeStart = 1286083, XrefRangeEnd = 1286085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSpecialKey(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_WriteSpecialKey_Public_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000A1EC4 File Offset: 0x000A00C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286087, RefRangeEnd = 1286089, XrefRangeStart = 1286087, XrefRangeEnd = 1286087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSpecialKey(ConsoleKeyInfo key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_IsSpecialKey_Public_Boolean_ConsoleKeyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000A1F28 File Offset: 0x000A0128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286091, RefRangeEnd = 1286093, XrefRangeStart = 1286089, XrefRangeEnd = 1286091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSpecialKey(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_IsSpecialKey_Public_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000A1F8C File Offset: 0x000A018C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286112, RefRangeEnd = 1286114, XrefRangeStart = 1286093, XrefRangeEnd = 1286112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetCursorPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_GetCursorPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000A1FD0 File Offset: 0x000A01D0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1286129, RefRangeEnd = 1286136, XrefRangeStart = 1286114, XrefRangeEnd = 1286129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckWindowDimensions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_CheckWindowDimensions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x000A2014 File Offset: 0x000A0214
		public unsafe virtual int WindowHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286136, XrefRangeEnd = 1286138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_get_WindowHeight_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x000A2064 File Offset: 0x000A0264
		public unsafe virtual int WindowWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286138, XrefRangeEnd = 1286140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_get_WindowWidth_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000A20B4 File Offset: 0x000A02B4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1286148, RefRangeEnd = 1286156, XrefRangeStart = 1286140, XrefRangeEnd = 1286148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToBuffer(int b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_AddToBuffer_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000A2108 File Offset: 0x000A0308
		[CallerCount(0)]
		public unsafe void AdjustBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_AdjustBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x000A214C File Offset: 0x000A034C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1286164, RefRangeEnd = 1286168, XrefRangeStart = 1286156, XrefRangeEnd = 1286164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleKeyInfo CreateKeyInfoFromInt(int n, bool alt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_CreateKeyInfoFromInt_Private_ConsoleKeyInfo_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000A21C4 File Offset: 0x000A03C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1286194, RefRangeEnd = 1286199, XrefRangeStart = 1286168, XrefRangeEnd = 1286194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetKeyFromBuffer(bool cooked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cooked;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_GetKeyFromBuffer_Private_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000A222C File Offset: 0x000A042C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1286222, RefRangeEnd = 1286225, XrefRangeStart = 1286199, XrefRangeEnd = 1286222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleKeyInfo ReadKeyInternal(out bool fresh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &fresh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_ReadKeyInternal_Private_ConsoleKeyInfo_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x000A2290 File Offset: 0x000A0490
		[CallerCount(0)]
		public unsafe bool InputPending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_InputPending_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000A22E0 File Offset: 0x000A04E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286225, XrefRangeEnd = 1286231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueEcho(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_QueueEcho_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x000A2334 File Offset: 0x000A0534
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1286234, RefRangeEnd = 1286237, XrefRangeStart = 1286231, XrefRangeEnd = 1286234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Echo(ConsoleKeyInfo key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_Echo_Private_Void_ConsoleKeyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x000A2388 File Offset: 0x000A0588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286237, XrefRangeEnd = 1286238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EchoFlush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_EchoFlush_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000A23CC File Offset: 0x000A05CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286268, RefRangeEnd = 1286269, XrefRangeStart = 1286238, XrefRangeEnd = 1286268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read([In] [Out] Il2CppStructArray<char> dest, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*dest = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000A2470 File Offset: 0x000A0670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286269, XrefRangeEnd = 1286272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ConsoleKeyInfo ReadKey(bool intercept)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intercept;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000A24D4 File Offset: 0x000A06D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286273, RefRangeEnd = 1286274, XrefRangeStart = 1286272, XrefRangeEnd = 1286273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_ReadLine_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x000A2520 File Offset: 0x000A0720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286275, RefRangeEnd = 1286276, XrefRangeStart = 1286274, XrefRangeEnd = 1286275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadToEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_ReadToEnd_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000A256C File Offset: 0x000A076C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286291, RefRangeEnd = 1286293, XrefRangeStart = 1286276, XrefRangeEnd = 1286291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadUntilConditionInternal(bool haltOnNewLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref haltOnNewLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_ReadUntilConditionInternal_Private_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x000A25CC File Offset: 0x000A07CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286304, RefRangeEnd = 1286306, XrefRangeStart = 1286293, XrefRangeEnd = 1286304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetCursorPosition(int left, int top)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_SetCursorPosition_Public_Virtual_Final_New_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x000A2634 File Offset: 0x000A0834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286613, RefRangeEnd = 1286614, XrefRangeStart = 1286306, XrefRangeEnd = 1286613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateKeyMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_CreateKeyMap_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x000A2678 File Offset: 0x000A0878
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286640, RefRangeEnd = 1286641, XrefRangeStart = 1286614, XrefRangeEnd = 1286640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitKeys()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_InitKeys_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x000A26BC File Offset: 0x000A08BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286648, RefRangeEnd = 1286649, XrefRangeStart = 1286641, XrefRangeEnd = 1286648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddStringMapping(TermInfoStrings s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoDriver.NativeMethodInfoPtr_AddStringMapping_Private_Void_TermInfoStrings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x000A2710 File Offset: 0x000A0910
		// Note: this type is marked as 'beforefieldinit'.
		static TermInfoDriver()
		{
			Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TermInfoDriver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr);
			TermInfoDriver.NativeFieldInfoPtr_native_terminal_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "native_terminal_size");
			TermInfoDriver.NativeFieldInfoPtr_terminal_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "terminal_size");
			TermInfoDriver.NativeFieldInfoPtr_locations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "locations");
			TermInfoDriver.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "reader");
			TermInfoDriver.NativeFieldInfoPtr_cursorLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "cursorLeft");
			TermInfoDriver.NativeFieldInfoPtr_cursorTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "cursorTop");
			TermInfoDriver.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "title");
			TermInfoDriver.NativeFieldInfoPtr_titleFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "titleFormat");
			TermInfoDriver.NativeFieldInfoPtr_cursorVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "cursorVisible");
			TermInfoDriver.NativeFieldInfoPtr_csrVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "csrVisible");
			TermInfoDriver.NativeFieldInfoPtr_csrInvisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "csrInvisible");
			TermInfoDriver.NativeFieldInfoPtr_clear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "clear");
			TermInfoDriver.NativeFieldInfoPtr_bell = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "bell");
			TermInfoDriver.NativeFieldInfoPtr_term = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "term");
			TermInfoDriver.NativeFieldInfoPtr_stdin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "stdin");
			TermInfoDriver.NativeFieldInfoPtr_stdout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "stdout");
			TermInfoDriver.NativeFieldInfoPtr_windowWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "windowWidth");
			TermInfoDriver.NativeFieldInfoPtr_windowHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "windowHeight");
			TermInfoDriver.NativeFieldInfoPtr_bufferHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "bufferHeight");
			TermInfoDriver.NativeFieldInfoPtr_bufferWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "bufferWidth");
			TermInfoDriver.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "buffer");
			TermInfoDriver.NativeFieldInfoPtr_readpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "readpos");
			TermInfoDriver.NativeFieldInfoPtr_writepos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "writepos");
			TermInfoDriver.NativeFieldInfoPtr_keypadXmit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "keypadXmit");
			TermInfoDriver.NativeFieldInfoPtr_keypadLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "keypadLocal");
			TermInfoDriver.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "inited");
			TermInfoDriver.NativeFieldInfoPtr_initLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "initLock");
			TermInfoDriver.NativeFieldInfoPtr_initKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "initKeys");
			TermInfoDriver.NativeFieldInfoPtr_origPair = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "origPair");
			TermInfoDriver.NativeFieldInfoPtr_origColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "origColors");
			TermInfoDriver.NativeFieldInfoPtr_cursorAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "cursorAddress");
			TermInfoDriver.NativeFieldInfoPtr_fgcolor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "fgcolor");
			TermInfoDriver.NativeFieldInfoPtr_setfgcolor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "setfgcolor");
			TermInfoDriver.NativeFieldInfoPtr_setbgcolor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "setbgcolor");
			TermInfoDriver.NativeFieldInfoPtr_maxColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "maxColors");
			TermInfoDriver.NativeFieldInfoPtr_noGetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "noGetPosition");
			TermInfoDriver.NativeFieldInfoPtr_keymap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "keymap");
			TermInfoDriver.NativeFieldInfoPtr_rootmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "rootmap");
			TermInfoDriver.NativeFieldInfoPtr_rl_startx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "rl_startx");
			TermInfoDriver.NativeFieldInfoPtr_rl_starty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "rl_starty");
			TermInfoDriver.NativeFieldInfoPtr_control_characters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "control_characters");
			TermInfoDriver.NativeFieldInfoPtr__consoleColorToAnsiCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "_consoleColorToAnsiCode");
			TermInfoDriver.NativeFieldInfoPtr_echobuf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "echobuf");
			TermInfoDriver.NativeFieldInfoPtr_echon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, "echon");
			TermInfoDriver.NativeMethodInfoPtr_TryTermInfoDir_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667469);
			TermInfoDriver.NativeMethodInfoPtr_SearchTerminfo_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667470);
			TermInfoDriver.NativeMethodInfoPtr_WriteConsole_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667471);
			TermInfoDriver.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667472);
			TermInfoDriver.NativeMethodInfoPtr_get_Initialized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667473);
			TermInfoDriver.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667474);
			TermInfoDriver.NativeMethodInfoPtr_IncrementX_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667475);
			TermInfoDriver.NativeMethodInfoPtr_WriteSpecialKey_Public_Void_ConsoleKeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667476);
			TermInfoDriver.NativeMethodInfoPtr_WriteSpecialKey_Public_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667477);
			TermInfoDriver.NativeMethodInfoPtr_IsSpecialKey_Public_Boolean_ConsoleKeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667478);
			TermInfoDriver.NativeMethodInfoPtr_IsSpecialKey_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667479);
			TermInfoDriver.NativeMethodInfoPtr_GetCursorPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667480);
			TermInfoDriver.NativeMethodInfoPtr_CheckWindowDimensions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667481);
			TermInfoDriver.NativeMethodInfoPtr_get_WindowHeight_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667482);
			TermInfoDriver.NativeMethodInfoPtr_get_WindowWidth_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667483);
			TermInfoDriver.NativeMethodInfoPtr_AddToBuffer_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667484);
			TermInfoDriver.NativeMethodInfoPtr_AdjustBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667485);
			TermInfoDriver.NativeMethodInfoPtr_CreateKeyInfoFromInt_Private_ConsoleKeyInfo_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667486);
			TermInfoDriver.NativeMethodInfoPtr_GetKeyFromBuffer_Private_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667487);
			TermInfoDriver.NativeMethodInfoPtr_ReadKeyInternal_Private_ConsoleKeyInfo_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667488);
			TermInfoDriver.NativeMethodInfoPtr_InputPending_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667489);
			TermInfoDriver.NativeMethodInfoPtr_QueueEcho_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667490);
			TermInfoDriver.NativeMethodInfoPtr_Echo_Private_Void_ConsoleKeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667491);
			TermInfoDriver.NativeMethodInfoPtr_EchoFlush_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667492);
			TermInfoDriver.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667493);
			TermInfoDriver.NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667494);
			TermInfoDriver.NativeMethodInfoPtr_ReadLine_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667495);
			TermInfoDriver.NativeMethodInfoPtr_ReadToEnd_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667496);
			TermInfoDriver.NativeMethodInfoPtr_ReadUntilConditionInternal_Private_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667497);
			TermInfoDriver.NativeMethodInfoPtr_SetCursorPosition_Public_Virtual_Final_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667498);
			TermInfoDriver.NativeMethodInfoPtr_CreateKeyMap_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667499);
			TermInfoDriver.NativeMethodInfoPtr_InitKeys_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667500);
			TermInfoDriver.NativeMethodInfoPtr_AddStringMapping_Private_Void_TermInfoStrings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoDriver>.NativeClassPtr, 100667501);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0000215C File Offset: 0x0000035C
		public TermInfoDriver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x000A2D44 File Offset: 0x000A0F44
		// (set) Token: 0x06001AD1 RID: 6865 RVA: 0x000A2D6F File Offset: 0x000A0F6F
		public unsafe static int* native_terminal_size
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TermInfoDriver.NativeFieldInfoPtr_native_terminal_size, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<int*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TermInfoDriver.NativeFieldInfoPtr_native_terminal_size, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x000A2D84 File Offset: 0x000A0F84
		// (set) Token: 0x06001AD3 RID: 6867 RVA: 0x000A2DA2 File Offset: 0x000A0FA2
		public unsafe static int terminal_size
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TermInfoDriver.NativeFieldInfoPtr_terminal_size, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TermInfoDriver.NativeFieldInfoPtr_terminal_size, (void*)(&value));
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001AD4 RID: 6868 RVA: 0x000A2DB4 File Offset: 0x000A0FB4
		// (set) Token: 0x06001AD5 RID: 6869 RVA: 0x000A2DDF File Offset: 0x000A0FDF
		public unsafe static Il2CppStringArray locations
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TermInfoDriver.NativeFieldInfoPtr_locations, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TermInfoDriver.NativeFieldInfoPtr_locations, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x000A2DF4 File Offset: 0x000A0FF4
		// (set) Token: 0x06001AD7 RID: 6871 RVA: 0x000A2E28 File Offset: 0x000A1028
		public unsafe TermInfoReader reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TermInfoReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x000A2E50 File Offset: 0x000A1050
		// (set) Token: 0x06001AD9 RID: 6873 RVA: 0x000A2E78 File Offset: 0x000A1078
		public unsafe int cursorLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorLeft)) = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x000A2E9C File Offset: 0x000A109C
		// (set) Token: 0x06001ADB RID: 6875 RVA: 0x000A2EC4 File Offset: 0x000A10C4
		public unsafe int cursorTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorTop)) = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000A2EE8 File Offset: 0x000A10E8
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x000A2F11 File Offset: 0x000A1111
		public unsafe string title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_title);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x000A2F38 File Offset: 0x000A1138
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x000A2F61 File Offset: 0x000A1161
		public unsafe string titleFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_titleFormat);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_titleFormat), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x000A2F88 File Offset: 0x000A1188
		// (set) Token: 0x06001AE1 RID: 6881 RVA: 0x000A2FB0 File Offset: 0x000A11B0
		public unsafe bool cursorVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorVisible);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorVisible)) = value;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x000A2FD4 File Offset: 0x000A11D4
		// (set) Token: 0x06001AE3 RID: 6883 RVA: 0x000A2FFD File Offset: 0x000A11FD
		public unsafe string csrVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_csrVisible);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_csrVisible), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x000A3024 File Offset: 0x000A1224
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x000A304D File Offset: 0x000A124D
		public unsafe string csrInvisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_csrInvisible);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_csrInvisible), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x000A3074 File Offset: 0x000A1274
		// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x000A309D File Offset: 0x000A129D
		public unsafe string clear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_clear);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_clear), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x000A30C4 File Offset: 0x000A12C4
		// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x000A30ED File Offset: 0x000A12ED
		public unsafe string bell
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_bell);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_bell), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000A3114 File Offset: 0x000A1314
		// (set) Token: 0x06001AEB RID: 6891 RVA: 0x000A313D File Offset: 0x000A133D
		public unsafe string term
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_term);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_term), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x000A3164 File Offset: 0x000A1364
		// (set) Token: 0x06001AED RID: 6893 RVA: 0x000A3198 File Offset: 0x000A1398
		public unsafe StreamReader stdin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_stdin);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_stdin), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x000A31C0 File Offset: 0x000A13C0
		// (set) Token: 0x06001AEF RID: 6895 RVA: 0x000A31F4 File Offset: 0x000A13F4
		public unsafe CStreamWriter stdout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_stdout);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CStreamWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_stdout), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000A321C File Offset: 0x000A141C
		// (set) Token: 0x06001AF1 RID: 6897 RVA: 0x000A3244 File Offset: 0x000A1444
		public unsafe int windowWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_windowWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_windowWidth)) = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000A3268 File Offset: 0x000A1468
		// (set) Token: 0x06001AF3 RID: 6899 RVA: 0x000A3290 File Offset: 0x000A1490
		public unsafe int windowHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_windowHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_windowHeight)) = value;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x000A32B4 File Offset: 0x000A14B4
		// (set) Token: 0x06001AF5 RID: 6901 RVA: 0x000A32DC File Offset: 0x000A14DC
		public unsafe int bufferHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_bufferHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_bufferHeight)) = value;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x000A3300 File Offset: 0x000A1500
		// (set) Token: 0x06001AF7 RID: 6903 RVA: 0x000A3328 File Offset: 0x000A1528
		public unsafe int bufferWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_bufferWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_bufferWidth)) = value;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x000A334C File Offset: 0x000A154C
		// (set) Token: 0x06001AF9 RID: 6905 RVA: 0x000A3380 File Offset: 0x000A1580
		public unsafe Il2CppStructArray<char> buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x000A33A8 File Offset: 0x000A15A8
		// (set) Token: 0x06001AFB RID: 6907 RVA: 0x000A33D0 File Offset: 0x000A15D0
		public unsafe int readpos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_readpos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_readpos)) = value;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x000A33F4 File Offset: 0x000A15F4
		// (set) Token: 0x06001AFD RID: 6909 RVA: 0x000A341C File Offset: 0x000A161C
		public unsafe int writepos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_writepos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_writepos)) = value;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x000A3440 File Offset: 0x000A1640
		// (set) Token: 0x06001AFF RID: 6911 RVA: 0x000A3469 File Offset: 0x000A1669
		public unsafe string keypadXmit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_keypadXmit);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_keypadXmit), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x000A3490 File Offset: 0x000A1690
		// (set) Token: 0x06001B01 RID: 6913 RVA: 0x000A34B9 File Offset: 0x000A16B9
		public unsafe string keypadLocal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_keypadLocal);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_keypadLocal), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000A34E0 File Offset: 0x000A16E0
		// (set) Token: 0x06001B03 RID: 6915 RVA: 0x000A3508 File Offset: 0x000A1708
		public unsafe bool inited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_inited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_inited)) = value;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x000A352C File Offset: 0x000A172C
		// (set) Token: 0x06001B05 RID: 6917 RVA: 0x000A3560 File Offset: 0x000A1760
		public unsafe Object initLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_initLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_initLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x000A3588 File Offset: 0x000A1788
		// (set) Token: 0x06001B07 RID: 6919 RVA: 0x000A35B0 File Offset: 0x000A17B0
		public unsafe bool initKeys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_initKeys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_initKeys)) = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x000A35D4 File Offset: 0x000A17D4
		// (set) Token: 0x06001B09 RID: 6921 RVA: 0x000A35FD File Offset: 0x000A17FD
		public unsafe string origPair
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_origPair);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_origPair), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x000A3624 File Offset: 0x000A1824
		// (set) Token: 0x06001B0B RID: 6923 RVA: 0x000A364D File Offset: 0x000A184D
		public unsafe string origColors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_origColors);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_origColors), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x000A3674 File Offset: 0x000A1874
		// (set) Token: 0x06001B0D RID: 6925 RVA: 0x000A369D File Offset: 0x000A189D
		public unsafe string cursorAddress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorAddress);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_cursorAddress), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x000A36C4 File Offset: 0x000A18C4
		// (set) Token: 0x06001B0F RID: 6927 RVA: 0x000A36EC File Offset: 0x000A18EC
		public unsafe ConsoleColor fgcolor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_fgcolor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_fgcolor)) = value;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000A3710 File Offset: 0x000A1910
		// (set) Token: 0x06001B11 RID: 6929 RVA: 0x000A3739 File Offset: 0x000A1939
		public unsafe string setfgcolor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_setfgcolor);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_setfgcolor), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x000A3760 File Offset: 0x000A1960
		// (set) Token: 0x06001B13 RID: 6931 RVA: 0x000A3789 File Offset: 0x000A1989
		public unsafe string setbgcolor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_setbgcolor);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_setbgcolor), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x000A37B0 File Offset: 0x000A19B0
		// (set) Token: 0x06001B15 RID: 6933 RVA: 0x000A37D8 File Offset: 0x000A19D8
		public unsafe int maxColors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_maxColors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_maxColors)) = value;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x000A37FC File Offset: 0x000A19FC
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x000A3824 File Offset: 0x000A1A24
		public unsafe bool noGetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_noGetPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_noGetPosition)) = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x000A3848 File Offset: 0x000A1A48
		// (set) Token: 0x06001B19 RID: 6937 RVA: 0x000A387C File Offset: 0x000A1A7C
		public unsafe Hashtable keymap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_keymap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_keymap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x000A38A4 File Offset: 0x000A1AA4
		// (set) Token: 0x06001B1B RID: 6939 RVA: 0x000A38D8 File Offset: 0x000A1AD8
		public unsafe ByteMatcher rootmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_rootmap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ByteMatcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_rootmap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x000A3900 File Offset: 0x000A1B00
		// (set) Token: 0x06001B1D RID: 6941 RVA: 0x000A3928 File Offset: 0x000A1B28
		public unsafe int rl_startx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_rl_startx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_rl_startx)) = value;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x000A394C File Offset: 0x000A1B4C
		// (set) Token: 0x06001B1F RID: 6943 RVA: 0x000A3974 File Offset: 0x000A1B74
		public unsafe int rl_starty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_rl_starty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_rl_starty)) = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x000A3998 File Offset: 0x000A1B98
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x000A39CC File Offset: 0x000A1BCC
		public unsafe Il2CppStructArray<byte> control_characters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_control_characters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_control_characters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x000A39F4 File Offset: 0x000A1BF4
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x000A3A1F File Offset: 0x000A1C1F
		public unsafe static Il2CppStructArray<int> _consoleColorToAnsiCode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TermInfoDriver.NativeFieldInfoPtr__consoleColorToAnsiCode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TermInfoDriver.NativeFieldInfoPtr__consoleColorToAnsiCode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000A3A34 File Offset: 0x000A1C34
		// (set) Token: 0x06001B25 RID: 6949 RVA: 0x000A3A68 File Offset: 0x000A1C68
		public unsafe Il2CppStructArray<char> echobuf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_echobuf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_echobuf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x000A3A90 File Offset: 0x000A1C90
		// (set) Token: 0x06001B27 RID: 6951 RVA: 0x000A3AB8 File Offset: 0x000A1CB8
		public unsafe int echon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_echon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoDriver.NativeFieldInfoPtr_echon)) = value;
			}
		}

		// Token: 0x0400189B RID: 6299
		private static readonly IntPtr NativeFieldInfoPtr_native_terminal_size;

		// Token: 0x0400189C RID: 6300
		private static readonly IntPtr NativeFieldInfoPtr_terminal_size;

		// Token: 0x0400189D RID: 6301
		private static readonly IntPtr NativeFieldInfoPtr_locations;

		// Token: 0x0400189E RID: 6302
		private static readonly IntPtr NativeFieldInfoPtr_reader;

		// Token: 0x0400189F RID: 6303
		private static readonly IntPtr NativeFieldInfoPtr_cursorLeft;

		// Token: 0x040018A0 RID: 6304
		private static readonly IntPtr NativeFieldInfoPtr_cursorTop;

		// Token: 0x040018A1 RID: 6305
		private static readonly IntPtr NativeFieldInfoPtr_title;

		// Token: 0x040018A2 RID: 6306
		private static readonly IntPtr NativeFieldInfoPtr_titleFormat;

		// Token: 0x040018A3 RID: 6307
		private static readonly IntPtr NativeFieldInfoPtr_cursorVisible;

		// Token: 0x040018A4 RID: 6308
		private static readonly IntPtr NativeFieldInfoPtr_csrVisible;

		// Token: 0x040018A5 RID: 6309
		private static readonly IntPtr NativeFieldInfoPtr_csrInvisible;

		// Token: 0x040018A6 RID: 6310
		private static readonly IntPtr NativeFieldInfoPtr_clear;

		// Token: 0x040018A7 RID: 6311
		private static readonly IntPtr NativeFieldInfoPtr_bell;

		// Token: 0x040018A8 RID: 6312
		private static readonly IntPtr NativeFieldInfoPtr_term;

		// Token: 0x040018A9 RID: 6313
		private static readonly IntPtr NativeFieldInfoPtr_stdin;

		// Token: 0x040018AA RID: 6314
		private static readonly IntPtr NativeFieldInfoPtr_stdout;

		// Token: 0x040018AB RID: 6315
		private static readonly IntPtr NativeFieldInfoPtr_windowWidth;

		// Token: 0x040018AC RID: 6316
		private static readonly IntPtr NativeFieldInfoPtr_windowHeight;

		// Token: 0x040018AD RID: 6317
		private static readonly IntPtr NativeFieldInfoPtr_bufferHeight;

		// Token: 0x040018AE RID: 6318
		private static readonly IntPtr NativeFieldInfoPtr_bufferWidth;

		// Token: 0x040018AF RID: 6319
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x040018B0 RID: 6320
		private static readonly IntPtr NativeFieldInfoPtr_readpos;

		// Token: 0x040018B1 RID: 6321
		private static readonly IntPtr NativeFieldInfoPtr_writepos;

		// Token: 0x040018B2 RID: 6322
		private static readonly IntPtr NativeFieldInfoPtr_keypadXmit;

		// Token: 0x040018B3 RID: 6323
		private static readonly IntPtr NativeFieldInfoPtr_keypadLocal;

		// Token: 0x040018B4 RID: 6324
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x040018B5 RID: 6325
		private static readonly IntPtr NativeFieldInfoPtr_initLock;

		// Token: 0x040018B6 RID: 6326
		private static readonly IntPtr NativeFieldInfoPtr_initKeys;

		// Token: 0x040018B7 RID: 6327
		private static readonly IntPtr NativeFieldInfoPtr_origPair;

		// Token: 0x040018B8 RID: 6328
		private static readonly IntPtr NativeFieldInfoPtr_origColors;

		// Token: 0x040018B9 RID: 6329
		private static readonly IntPtr NativeFieldInfoPtr_cursorAddress;

		// Token: 0x040018BA RID: 6330
		private static readonly IntPtr NativeFieldInfoPtr_fgcolor;

		// Token: 0x040018BB RID: 6331
		private static readonly IntPtr NativeFieldInfoPtr_setfgcolor;

		// Token: 0x040018BC RID: 6332
		private static readonly IntPtr NativeFieldInfoPtr_setbgcolor;

		// Token: 0x040018BD RID: 6333
		private static readonly IntPtr NativeFieldInfoPtr_maxColors;

		// Token: 0x040018BE RID: 6334
		private static readonly IntPtr NativeFieldInfoPtr_noGetPosition;

		// Token: 0x040018BF RID: 6335
		private static readonly IntPtr NativeFieldInfoPtr_keymap;

		// Token: 0x040018C0 RID: 6336
		private static readonly IntPtr NativeFieldInfoPtr_rootmap;

		// Token: 0x040018C1 RID: 6337
		private static readonly IntPtr NativeFieldInfoPtr_rl_startx;

		// Token: 0x040018C2 RID: 6338
		private static readonly IntPtr NativeFieldInfoPtr_rl_starty;

		// Token: 0x040018C3 RID: 6339
		private static readonly IntPtr NativeFieldInfoPtr_control_characters;

		// Token: 0x040018C4 RID: 6340
		private static readonly IntPtr NativeFieldInfoPtr__consoleColorToAnsiCode;

		// Token: 0x040018C5 RID: 6341
		private static readonly IntPtr NativeFieldInfoPtr_echobuf;

		// Token: 0x040018C6 RID: 6342
		private static readonly IntPtr NativeFieldInfoPtr_echon;

		// Token: 0x040018C7 RID: 6343
		private static readonly IntPtr NativeMethodInfoPtr_TryTermInfoDir_Private_Static_String_String_String_0;

		// Token: 0x040018C8 RID: 6344
		private static readonly IntPtr NativeMethodInfoPtr_SearchTerminfo_Private_Static_String_String_0;

		// Token: 0x040018C9 RID: 6345
		private static readonly IntPtr NativeMethodInfoPtr_WriteConsole_Private_Void_String_0;

		// Token: 0x040018CA RID: 6346
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040018CB RID: 6347
		private static readonly IntPtr NativeMethodInfoPtr_get_Initialized_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040018CC RID: 6348
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_0;

		// Token: 0x040018CD RID: 6349
		private static readonly IntPtr NativeMethodInfoPtr_IncrementX_Private_Void_0;

		// Token: 0x040018CE RID: 6350
		private static readonly IntPtr NativeMethodInfoPtr_WriteSpecialKey_Public_Void_ConsoleKeyInfo_0;

		// Token: 0x040018CF RID: 6351
		private static readonly IntPtr NativeMethodInfoPtr_WriteSpecialKey_Public_Void_Char_0;

		// Token: 0x040018D0 RID: 6352
		private static readonly IntPtr NativeMethodInfoPtr_IsSpecialKey_Public_Boolean_ConsoleKeyInfo_0;

		// Token: 0x040018D1 RID: 6353
		private static readonly IntPtr NativeMethodInfoPtr_IsSpecialKey_Public_Boolean_Char_0;

		// Token: 0x040018D2 RID: 6354
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPosition_Private_Void_0;

		// Token: 0x040018D3 RID: 6355
		private static readonly IntPtr NativeMethodInfoPtr_CheckWindowDimensions_Private_Void_0;

		// Token: 0x040018D4 RID: 6356
		private static readonly IntPtr NativeMethodInfoPtr_get_WindowHeight_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040018D5 RID: 6357
		private static readonly IntPtr NativeMethodInfoPtr_get_WindowWidth_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040018D6 RID: 6358
		private static readonly IntPtr NativeMethodInfoPtr_AddToBuffer_Private_Void_Int32_0;

		// Token: 0x040018D7 RID: 6359
		private static readonly IntPtr NativeMethodInfoPtr_AdjustBuffer_Private_Void_0;

		// Token: 0x040018D8 RID: 6360
		private static readonly IntPtr NativeMethodInfoPtr_CreateKeyInfoFromInt_Private_ConsoleKeyInfo_Int32_Boolean_0;

		// Token: 0x040018D9 RID: 6361
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyFromBuffer_Private_Object_Boolean_0;

		// Token: 0x040018DA RID: 6362
		private static readonly IntPtr NativeMethodInfoPtr_ReadKeyInternal_Private_ConsoleKeyInfo_byref_Boolean_0;

		// Token: 0x040018DB RID: 6363
		private static readonly IntPtr NativeMethodInfoPtr_InputPending_Private_Boolean_0;

		// Token: 0x040018DC RID: 6364
		private static readonly IntPtr NativeMethodInfoPtr_QueueEcho_Private_Void_Char_0;

		// Token: 0x040018DD RID: 6365
		private static readonly IntPtr NativeMethodInfoPtr_Echo_Private_Void_ConsoleKeyInfo_0;

		// Token: 0x040018DE RID: 6366
		private static readonly IntPtr NativeMethodInfoPtr_EchoFlush_Private_Void_0;

		// Token: 0x040018DF RID: 6367
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040018E0 RID: 6368
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0;

		// Token: 0x040018E1 RID: 6369
		private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Public_Virtual_Final_New_String_0;

		// Token: 0x040018E2 RID: 6370
		private static readonly IntPtr NativeMethodInfoPtr_ReadToEnd_Public_String_0;

		// Token: 0x040018E3 RID: 6371
		private static readonly IntPtr NativeMethodInfoPtr_ReadUntilConditionInternal_Private_String_Boolean_0;

		// Token: 0x040018E4 RID: 6372
		private static readonly IntPtr NativeMethodInfoPtr_SetCursorPosition_Public_Virtual_Final_New_Void_Int32_Int32_0;

		// Token: 0x040018E5 RID: 6373
		private static readonly IntPtr NativeMethodInfoPtr_CreateKeyMap_Private_Void_0;

		// Token: 0x040018E6 RID: 6374
		private static readonly IntPtr NativeMethodInfoPtr_InitKeys_Private_Void_0;

		// Token: 0x040018E7 RID: 6375
		private static readonly IntPtr NativeMethodInfoPtr_AddStringMapping_Private_Void_TermInfoStrings_0;
	}
}
