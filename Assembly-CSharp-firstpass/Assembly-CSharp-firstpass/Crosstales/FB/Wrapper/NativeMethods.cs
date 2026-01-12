using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace Crosstales.FB.Wrapper
{
	// Token: 0x02000069 RID: 105
	public static class NativeMethods : Object
	{
		// Token: 0x06000681 RID: 1665 RVA: 0x000209F4 File Offset: 0x0001EBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035869, XrefRangeEnd = 1035874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetOpenFileName(ref NativeMethods.OpenFileName ofn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(ofn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetOpenFileName_Public_Static_Boolean_byref_OpenFileName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00020A50 File Offset: 0x0001EC50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035874, XrefRangeEnd = 1035879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetSaveFileName(ref NativeMethods.OpenFileName sfn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sfn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetSaveFileName_Public_Static_Boolean_byref_OpenFileName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00020AAC File Offset: 0x0001ECAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035879, XrefRangeEnd = 1035893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SHBrowseForFolder(ref NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique lpbi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(lpbi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SHBrowseForFolder_Internal_Static_IntPtr_byref_ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00020B08 File Offset: 0x0001ED08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1035895, RefRangeEnd = 1035897, XrefRangeStart = 1035893, XrefRangeEnd = 1035895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SHGetPathFromIDList(IntPtr pidl, IntPtr pszPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pidl;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pszPath;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SHGetPathFromIDList_Internal_Static_Boolean_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00020B70 File Offset: 0x0001ED70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035897, XrefRangeEnd = 1035899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetActiveWindow()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetActiveWindow_Internal_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00020BB4 File Offset: 0x0001EDB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035899, XrefRangeEnd = 1035901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SendMessage(HandleRef hWnd, uint Msg, int wParam, IntPtr lParam)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hWnd));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Msg;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wParam;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lParam;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SendMessage_Public_Static_IntPtr_HandleRef_UInt32_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00020C4C File Offset: 0x0001EE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035901, XrefRangeEnd = 1035903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SendMessage(HandleRef hWnd, int msg, int wParam, string lParam)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hWnd));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msg;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wParam;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lParam);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_SendMessage_Public_Static_IntPtr_HandleRef_Int32_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00020CE8 File Offset: 0x0001EEE8
		// Note: this type is marked as 'beforefieldinit'.
		static NativeMethods()
		{
			Il2CppClassPointerStore<NativeMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Wrapper", "NativeMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr);
			NativeMethods.NativeMethodInfoPtr_GetOpenFileName_Public_Static_Boolean_byref_OpenFileName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664028);
			NativeMethods.NativeMethodInfoPtr_GetSaveFileName_Public_Static_Boolean_byref_OpenFileName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664029);
			NativeMethods.NativeMethodInfoPtr_SHBrowseForFolder_Internal_Static_IntPtr_byref_ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664030);
			NativeMethods.NativeMethodInfoPtr_SHGetPathFromIDList_Internal_Static_Boolean_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664031);
			NativeMethods.NativeMethodInfoPtr_GetActiveWindow_Internal_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664032);
			NativeMethods.NativeMethodInfoPtr_SendMessage_Public_Static_IntPtr_HandleRef_UInt32_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664033);
			NativeMethods.NativeMethodInfoPtr_SendMessage_Public_Static_IntPtr_HandleRef_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664034);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000027A0 File Offset: 0x000009A0
		public NativeMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_GetOpenFileName_Public_Static_Boolean_byref_OpenFileName_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_GetSaveFileName_Public_Static_Boolean_byref_OpenFileName_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_SHBrowseForFolder_Internal_Static_IntPtr_byref_ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_SHGetPathFromIDList_Internal_Static_Boolean_IntPtr_IntPtr_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveWindow_Internal_Static_IntPtr_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_SendMessage_Public_Static_IntPtr_HandleRef_UInt32_Int32_IntPtr_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_SendMessage_Public_Static_IntPtr_HandleRef_Int32_Int32_String_0;

		// Token: 0x0200006A RID: 106
		public sealed class BrowseCallbackProc : MulticastDelegate
		{
			// Token: 0x0600068A RID: 1674 RVA: 0x00020DA4 File Offset: 0x0001EFA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BrowseCallbackProc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeMethods.BrowseCallbackProc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600068B RID: 1675 RVA: 0x00020E1C File Offset: 0x0001F01C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Invoke(IntPtr hwnd, int uMsg, IntPtr lParam, IntPtr lpData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hwnd;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uMsg;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lParam;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600068C RID: 1676 RVA: 0x00020EB8 File Offset: 0x0001F0B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035794, XrefRangeEnd = 1035805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr hwnd, int uMsg, IntPtr lParam, IntPtr lpData, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hwnd;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uMsg;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lParam;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpData;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_Int32_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600068D RID: 1677 RVA: 0x00020F8C File Offset: 0x0001F18C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600068E RID: 1678 RVA: 0x00020FF4 File Offset: 0x0001F1F4
			// Note: this type is marked as 'beforefieldinit'.
			static BrowseCallbackProc()
			{
				Il2CppClassPointerStore<NativeMethods.BrowseCallbackProc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "BrowseCallbackProc");
				NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.BrowseCallbackProc>.NativeClassPtr, 100664035);
				NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.BrowseCallbackProc>.NativeClassPtr, 100664036);
				NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_Int32_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.BrowseCallbackProc>.NativeClassPtr, 100664037);
				NativeMethods.BrowseCallbackProc.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.BrowseCallbackProc>.NativeClassPtr, 100664038);
			}

			// Token: 0x0600068F RID: 1679 RVA: 0x000197D5 File Offset: 0x000179D5
			public BrowseCallbackProc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000690 RID: 1680 RVA: 0x00021065 File Offset: 0x0001F265
			public static implicit operator NativeMethods.BrowseCallbackProc(Func<IntPtr, int, IntPtr, IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<NativeMethods.BrowseCallbackProc>(A_0);
			}

			// Token: 0x06000691 RID: 1681 RVA: 0x0002106D File Offset: 0x0001F26D
			public static NativeMethods.BrowseCallbackProc operator +(NativeMethods.BrowseCallbackProc A_0, NativeMethods.BrowseCallbackProc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<NativeMethods.BrowseCallbackProc>();
			}

			// Token: 0x06000692 RID: 1682 RVA: 0x0002107B File Offset: 0x0001F27B
			public static NativeMethods.BrowseCallbackProc operator -(NativeMethods.BrowseCallbackProc A_0, NativeMethods.BrowseCallbackProc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<NativeMethods.BrowseCallbackProc>();
				}
				return delegate2;
			}

			// Token: 0x040004A1 RID: 1185
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040004A2 RID: 1186
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_IntPtr_0;

			// Token: 0x040004A3 RID: 1187
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_Int32_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x040004A4 RID: 1188
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Int32_IAsyncResult_0;
		}

		// Token: 0x0200006B RID: 107
		[StructLayout(3, CharSet = 3)]
		public sealed class OpenFileName : ValueType
		{
			// Token: 0x06000693 RID: 1683 RVA: 0x0002108C File Offset: 0x0001F28C
			// Note: this type is marked as 'beforefieldinit'.
			static OpenFileName()
			{
				Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "OpenFileName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr);
				NativeMethods.OpenFileName.NativeFieldInfoPtr_structSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "structSize");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_dlgOwner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "dlgOwner");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "instance");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_filter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "filter");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_customFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "customFilter");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_maxCustFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "maxCustFilter");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_filterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "filterIndex");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "file");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_maxFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "maxFile");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_fileTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "fileTitle");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_maxFileTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "maxFileTitle");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_initialDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "initialDir");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "title");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "flags");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_fileOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "fileOffset");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_fileExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "fileExtension");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_defExt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "defExt");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_custData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "custData");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_hook = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "hook");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_templateName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "templateName");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_reservedPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "reservedPtr");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_reservedInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "reservedInt");
				NativeMethods.OpenFileName.NativeFieldInfoPtr_flagsEx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr, "flagsEx");
			}

			// Token: 0x06000694 RID: 1684 RVA: 0x00002827 File Offset: 0x00000A27
			public OpenFileName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000695 RID: 1685 RVA: 0x00021283 File Offset: 0x0001F483
			public OpenFileName()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeMethods.OpenFileName>.NativeClassPtr))
			{
			}

			// Token: 0x17000206 RID: 518
			// (get) Token: 0x06000696 RID: 1686 RVA: 0x00021298 File Offset: 0x0001F498
			// (set) Token: 0x06000697 RID: 1687 RVA: 0x000212C0 File Offset: 0x0001F4C0
			public unsafe int structSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_structSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_structSize)) = value;
				}
			}

			// Token: 0x17000207 RID: 519
			// (get) Token: 0x06000698 RID: 1688 RVA: 0x000212E4 File Offset: 0x0001F4E4
			// (set) Token: 0x06000699 RID: 1689 RVA: 0x0002130C File Offset: 0x0001F50C
			public unsafe IntPtr dlgOwner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_dlgOwner);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_dlgOwner)) = value;
				}
			}

			// Token: 0x17000208 RID: 520
			// (get) Token: 0x0600069A RID: 1690 RVA: 0x00021330 File Offset: 0x0001F530
			// (set) Token: 0x0600069B RID: 1691 RVA: 0x00021358 File Offset: 0x0001F558
			public unsafe IntPtr instance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_instance);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_instance)) = value;
				}
			}

			// Token: 0x17000209 RID: 521
			// (get) Token: 0x0600069C RID: 1692 RVA: 0x0002137C File Offset: 0x0001F57C
			// (set) Token: 0x0600069D RID: 1693 RVA: 0x000213A5 File Offset: 0x0001F5A5
			public unsafe string filter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_filter);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_filter), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700020A RID: 522
			// (get) Token: 0x0600069E RID: 1694 RVA: 0x000213CC File Offset: 0x0001F5CC
			// (set) Token: 0x0600069F RID: 1695 RVA: 0x000213F5 File Offset: 0x0001F5F5
			public unsafe string customFilter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_customFilter);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_customFilter), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700020B RID: 523
			// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0002141C File Offset: 0x0001F61C
			// (set) Token: 0x060006A1 RID: 1697 RVA: 0x00021444 File Offset: 0x0001F644
			public unsafe int maxCustFilter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_maxCustFilter);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_maxCustFilter)) = value;
				}
			}

			// Token: 0x1700020C RID: 524
			// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00021468 File Offset: 0x0001F668
			// (set) Token: 0x060006A3 RID: 1699 RVA: 0x00021490 File Offset: 0x0001F690
			public unsafe int filterIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_filterIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_filterIndex)) = value;
				}
			}

			// Token: 0x1700020D RID: 525
			// (get) Token: 0x060006A4 RID: 1700 RVA: 0x000214B4 File Offset: 0x0001F6B4
			// (set) Token: 0x060006A5 RID: 1701 RVA: 0x000214DC File Offset: 0x0001F6DC
			public unsafe IntPtr file
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_file);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_file)) = value;
				}
			}

			// Token: 0x1700020E RID: 526
			// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00021500 File Offset: 0x0001F700
			// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00021528 File Offset: 0x0001F728
			public unsafe int maxFile
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_maxFile);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_maxFile)) = value;
				}
			}

			// Token: 0x1700020F RID: 527
			// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0002154C File Offset: 0x0001F74C
			// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00021575 File Offset: 0x0001F775
			public unsafe string fileTitle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_fileTitle);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_fileTitle), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000210 RID: 528
			// (get) Token: 0x060006AA RID: 1706 RVA: 0x0002159C File Offset: 0x0001F79C
			// (set) Token: 0x060006AB RID: 1707 RVA: 0x000215C4 File Offset: 0x0001F7C4
			public unsafe int maxFileTitle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_maxFileTitle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_maxFileTitle)) = value;
				}
			}

			// Token: 0x17000211 RID: 529
			// (get) Token: 0x060006AC RID: 1708 RVA: 0x000215E8 File Offset: 0x0001F7E8
			// (set) Token: 0x060006AD RID: 1709 RVA: 0x00021611 File Offset: 0x0001F811
			public unsafe string initialDir
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_initialDir);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_initialDir), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000212 RID: 530
			// (get) Token: 0x060006AE RID: 1710 RVA: 0x00021638 File Offset: 0x0001F838
			// (set) Token: 0x060006AF RID: 1711 RVA: 0x00021661 File Offset: 0x0001F861
			public unsafe string title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_title);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000213 RID: 531
			// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00021688 File Offset: 0x0001F888
			// (set) Token: 0x060006B1 RID: 1713 RVA: 0x000216B0 File Offset: 0x0001F8B0
			public unsafe int flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_flags)) = value;
				}
			}

			// Token: 0x17000214 RID: 532
			// (get) Token: 0x060006B2 RID: 1714 RVA: 0x000216D4 File Offset: 0x0001F8D4
			// (set) Token: 0x060006B3 RID: 1715 RVA: 0x000216FC File Offset: 0x0001F8FC
			public unsafe ushort fileOffset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_fileOffset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_fileOffset)) = value;
				}
			}

			// Token: 0x17000215 RID: 533
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00021720 File Offset: 0x0001F920
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00021748 File Offset: 0x0001F948
			public unsafe ushort fileExtension
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_fileExtension);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_fileExtension)) = value;
				}
			}

			// Token: 0x17000216 RID: 534
			// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0002176C File Offset: 0x0001F96C
			// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00021795 File Offset: 0x0001F995
			public unsafe string defExt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_defExt);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_defExt), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000217 RID: 535
			// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000217BC File Offset: 0x0001F9BC
			// (set) Token: 0x060006B9 RID: 1721 RVA: 0x000217E5 File Offset: 0x0001F9E5
			public unsafe string custData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_custData);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_custData), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000218 RID: 536
			// (get) Token: 0x060006BA RID: 1722 RVA: 0x0002180C File Offset: 0x0001FA0C
			// (set) Token: 0x060006BB RID: 1723 RVA: 0x00021834 File Offset: 0x0001FA34
			public unsafe IntPtr hook
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_hook);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_hook)) = value;
				}
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x060006BC RID: 1724 RVA: 0x00021858 File Offset: 0x0001FA58
			// (set) Token: 0x060006BD RID: 1725 RVA: 0x00021881 File Offset: 0x0001FA81
			public unsafe string templateName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_templateName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_templateName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x060006BE RID: 1726 RVA: 0x000218A8 File Offset: 0x0001FAA8
			// (set) Token: 0x060006BF RID: 1727 RVA: 0x000218D0 File Offset: 0x0001FAD0
			public unsafe IntPtr reservedPtr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_reservedPtr);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_reservedPtr)) = value;
				}
			}

			// Token: 0x1700021B RID: 539
			// (get) Token: 0x060006C0 RID: 1728 RVA: 0x000218F4 File Offset: 0x0001FAF4
			// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0002191C File Offset: 0x0001FB1C
			public unsafe int reservedInt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_reservedInt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_reservedInt)) = value;
				}
			}

			// Token: 0x1700021C RID: 540
			// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00021940 File Offset: 0x0001FB40
			// (set) Token: 0x060006C3 RID: 1731 RVA: 0x00021968 File Offset: 0x0001FB68
			public unsafe int flagsEx
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_flagsEx);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.OpenFileName.NativeFieldInfoPtr_flagsEx)) = value;
				}
			}

			// Token: 0x040004A5 RID: 1189
			private static readonly IntPtr NativeFieldInfoPtr_structSize;

			// Token: 0x040004A6 RID: 1190
			private static readonly IntPtr NativeFieldInfoPtr_dlgOwner;

			// Token: 0x040004A7 RID: 1191
			private static readonly IntPtr NativeFieldInfoPtr_instance;

			// Token: 0x040004A8 RID: 1192
			private static readonly IntPtr NativeFieldInfoPtr_filter;

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeFieldInfoPtr_customFilter;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeFieldInfoPtr_maxCustFilter;

			// Token: 0x040004AB RID: 1195
			private static readonly IntPtr NativeFieldInfoPtr_filterIndex;

			// Token: 0x040004AC RID: 1196
			private static readonly IntPtr NativeFieldInfoPtr_file;

			// Token: 0x040004AD RID: 1197
			private static readonly IntPtr NativeFieldInfoPtr_maxFile;

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeFieldInfoPtr_fileTitle;

			// Token: 0x040004AF RID: 1199
			private static readonly IntPtr NativeFieldInfoPtr_maxFileTitle;

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeFieldInfoPtr_initialDir;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeFieldInfoPtr_title;

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeFieldInfoPtr_flags;

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeFieldInfoPtr_fileOffset;

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeFieldInfoPtr_fileExtension;

			// Token: 0x040004B5 RID: 1205
			private static readonly IntPtr NativeFieldInfoPtr_defExt;

			// Token: 0x040004B6 RID: 1206
			private static readonly IntPtr NativeFieldInfoPtr_custData;

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeFieldInfoPtr_hook;

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeFieldInfoPtr_templateName;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeFieldInfoPtr_reservedPtr;

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeFieldInfoPtr_reservedInt;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeFieldInfoPtr_flagsEx;
		}

		// Token: 0x0200006C RID: 108
		[ObfuscatedName("Crosstales.FB.Wrapper.NativeMethods/BROWSEINFO")]
		[StructLayout(3, CharSet = 3)]
		public sealed class ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique : ValueType
		{
			// Token: 0x060006C4 RID: 1732 RVA: 0x0002198C File Offset: 0x0001FB8C
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique()
			{
				Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "BROWSEINFO");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr);
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_dlgOwner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "dlgOwner");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_pidlRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "pidlRoot");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_pszDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "pszDisplayName");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lpszTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "lpszTitle");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_ulFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "ulFlags");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lpfn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "lpfn");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lParam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "lParam");
				NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_iImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr, "iImage");
			}

			// Token: 0x060006C5 RID: 1733 RVA: 0x00002827 File Offset: 0x00000A27
			public ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x00021A57 File Offset: 0x0001FC57
			public ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique>.NativeClassPtr))
			{
			}

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00021A6C File Offset: 0x0001FC6C
			// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00021A94 File Offset: 0x0001FC94
			public unsafe IntPtr dlgOwner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_dlgOwner);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_dlgOwner)) = value;
				}
			}

			// Token: 0x1700021E RID: 542
			// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00021AB8 File Offset: 0x0001FCB8
			// (set) Token: 0x060006CA RID: 1738 RVA: 0x00021AE0 File Offset: 0x0001FCE0
			public unsafe IntPtr pidlRoot
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_pidlRoot);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_pidlRoot)) = value;
				}
			}

			// Token: 0x1700021F RID: 543
			// (get) Token: 0x060006CB RID: 1739 RVA: 0x00021B04 File Offset: 0x0001FD04
			// (set) Token: 0x060006CC RID: 1740 RVA: 0x00021B2C File Offset: 0x0001FD2C
			public unsafe IntPtr pszDisplayName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_pszDisplayName);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_pszDisplayName)) = value;
				}
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x060006CD RID: 1741 RVA: 0x00021B50 File Offset: 0x0001FD50
			// (set) Token: 0x060006CE RID: 1742 RVA: 0x00021B79 File Offset: 0x0001FD79
			public unsafe string lpszTitle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lpszTitle);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lpszTitle), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000221 RID: 545
			// (get) Token: 0x060006CF RID: 1743 RVA: 0x00021BA0 File Offset: 0x0001FDA0
			// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00021BC8 File Offset: 0x0001FDC8
			public unsafe uint ulFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_ulFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_ulFlags)) = value;
				}
			}

			// Token: 0x17000222 RID: 546
			// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00021BEC File Offset: 0x0001FDEC
			// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00021C20 File Offset: 0x0001FE20
			public unsafe NativeMethods.BrowseCallbackProc lpfn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lpfn);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeMethods.BrowseCallbackProc>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lpfn), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000223 RID: 547
			// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00021C48 File Offset: 0x0001FE48
			// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00021C70 File Offset: 0x0001FE70
			public unsafe IntPtr lParam
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lParam);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_lParam)) = value;
				}
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00021C94 File Offset: 0x0001FE94
			// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00021CBC File Offset: 0x0001FEBC
			public unsafe int iImage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_iImage);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIndlpiInpsStlpInUIulUnique.NativeFieldInfoPtr_iImage)) = value;
				}
			}

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeFieldInfoPtr_dlgOwner;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeFieldInfoPtr_pidlRoot;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeFieldInfoPtr_pszDisplayName;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeFieldInfoPtr_lpszTitle;

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeFieldInfoPtr_ulFlags;

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeFieldInfoPtr_lpfn;

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeFieldInfoPtr_lParam;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeFieldInfoPtr_iImage;
		}

		// Token: 0x0200006D RID: 109
		[ComImport]
		public class IShellItem : Il2CppObjectBase
		{
			// Token: 0x060006D7 RID: 1751 RVA: 0x00021CE0 File Offset: 0x0001FEE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035805, XrefRangeEnd = 1035806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void BindToHandler()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IShellItem.NativeMethodInfoPtr_BindToHandler_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x00021D30 File Offset: 0x0001FF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035806, XrefRangeEnd = 1035807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetParent()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IShellItem.NativeMethodInfoPtr_GetParent_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x00021D80 File Offset: 0x0001FF80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035807, XrefRangeEnd = 1035811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetDisplayName([In] EnumPrivateSealedvaSI10SISISISISISISIUnique sigdnName, out string ppszName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sigdnName;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IShellItem.NativeMethodInfoPtr_GetDisplayName_Public_Abstract_Virtual_New_Void_EnumPrivateSealedvaSI10SISISISISISISIUnique_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				ppszName = IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060006DA RID: 1754 RVA: 0x00021E08 File Offset: 0x00020008
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035811, XrefRangeEnd = 1035812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetAttributes()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IShellItem.NativeMethodInfoPtr_GetAttributes_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006DB RID: 1755 RVA: 0x00021E58 File Offset: 0x00020058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035812, XrefRangeEnd = 1035813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Compare()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IShellItem.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006DC RID: 1756 RVA: 0x00021EA8 File Offset: 0x000200A8
			// Note: this type is marked as 'beforefieldinit'.
			static IShellItem()
			{
				Il2CppClassPointerStore<NativeMethods.IShellItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "IShellItem");
				NativeMethods.IShellItem.NativeMethodInfoPtr_BindToHandler_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IShellItem>.NativeClassPtr, 100664039);
				NativeMethods.IShellItem.NativeMethodInfoPtr_GetParent_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IShellItem>.NativeClassPtr, 100664040);
				NativeMethods.IShellItem.NativeMethodInfoPtr_GetDisplayName_Public_Abstract_Virtual_New_Void_EnumPrivateSealedvaSI10SISISISISISISIUnique_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IShellItem>.NativeClassPtr, 100664041);
				NativeMethods.IShellItem.NativeMethodInfoPtr_GetAttributes_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IShellItem>.NativeClassPtr, 100664042);
				NativeMethods.IShellItem.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IShellItem>.NativeClassPtr, 100664043);
			}

			// Token: 0x060006DD RID: 1757 RVA: 0x00021F2D File Offset: 0x0002012D
			public IShellItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004C4 RID: 1220
			private static readonly IntPtr NativeMethodInfoPtr_BindToHandler_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004C5 RID: 1221
			private static readonly IntPtr NativeMethodInfoPtr_GetParent_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004C6 RID: 1222
			private static readonly IntPtr NativeMethodInfoPtr_GetDisplayName_Public_Abstract_Virtual_New_Void_EnumPrivateSealedvaSI10SISISISISISISIUnique_byref_String_0;

			// Token: 0x040004C7 RID: 1223
			private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004C8 RID: 1224
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Void_0;
		}

		// Token: 0x0200006E RID: 110
		[ComImport]
		public class FileOpenDialog : __Il2CppComObject
		{
			// Token: 0x060006DE RID: 1758 RVA: 0x00021F38 File Offset: 0x00020138
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035813, XrefRangeEnd = 1035815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FileOpenDialog()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeMethods.FileOpenDialog>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.FileOpenDialog.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006DF RID: 1759 RVA: 0x00021F84 File Offset: 0x00020184
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035815, XrefRangeEnd = 1035816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe void Finalize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.FileOpenDialog.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x00021FD4 File Offset: 0x000201D4
			// Note: this type is marked as 'beforefieldinit'.
			static FileOpenDialog()
			{
				Il2CppClassPointerStore<NativeMethods.FileOpenDialog>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "FileOpenDialog");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.FileOpenDialog>.NativeClassPtr);
				NativeMethods.FileOpenDialog.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.FileOpenDialog>.NativeClassPtr, 100664044);
				NativeMethods.FileOpenDialog.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.FileOpenDialog>.NativeClassPtr, 100664512);
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x00022027 File Offset: 0x00020227
			public FileOpenDialog(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004C9 RID: 1225
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004CA RID: 1226
			private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
		}

		// Token: 0x0200006F RID: 111
		[ComImport]
		public class IFileOpenDialog : Il2CppObjectBase
		{
			// Token: 0x060006E2 RID: 1762 RVA: 0x00022030 File Offset: 0x00020230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035816, XrefRangeEnd = 1035817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual uint Show([In] IntPtr parent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref parent;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_UInt32_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006E3 RID: 1763 RVA: 0x000220A0 File Offset: 0x000202A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035817, XrefRangeEnd = 1035818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetFileTypes()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileTypes_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E4 RID: 1764 RVA: 0x000220F0 File Offset: 0x000202F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035818, XrefRangeEnd = 1035819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetFileTypeIndex([In] uint iFileType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref iFileType;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileTypeIndex_Public_Abstract_Virtual_New_Void_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x00022150 File Offset: 0x00020350
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035819, XrefRangeEnd = 1035820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetFileTypeIndex(out uint piFileType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &piFileType;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetFileTypeIndex_Public_Abstract_Virtual_New_Void_byref_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x000221B0 File Offset: 0x000203B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035820, XrefRangeEnd = 1035821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Advise()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Advise_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E7 RID: 1767 RVA: 0x00022200 File Offset: 0x00020400
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035821, XrefRangeEnd = 1035822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Unadvise()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Unadvise_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E8 RID: 1768 RVA: 0x00022250 File Offset: 0x00020450
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035822, XrefRangeEnd = 1035823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetOptions([In] EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique fos)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref fos;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetOptions_Public_Abstract_Virtual_New_Void_EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006E9 RID: 1769 RVA: 0x000222B0 File Offset: 0x000204B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035823, XrefRangeEnd = 1035824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetOptions(out EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique pfos)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &pfos;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetOptions_Public_Abstract_Virtual_New_Void_byref_EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x00022310 File Offset: 0x00020510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035824, XrefRangeEnd = 1035828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetDefaultFolder(NativeMethods.IShellItem psi)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(psi);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetDefaultFolder_Public_Abstract_Virtual_New_Void_IShellItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00022374 File Offset: 0x00020574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035828, XrefRangeEnd = 1035832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetFolder([In] NativeMethods.IShellItem psi)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(psi);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFolder_Public_Abstract_Virtual_New_Void_IShellItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006EC RID: 1772 RVA: 0x000223D8 File Offset: 0x000205D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035832, XrefRangeEnd = 1035838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetFolder(out NativeMethods.IShellItem ppsi)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetFolder_Public_Abstract_Virtual_New_Void_byref_IShellItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					ppsi = ((intPtr4 == 0) ? null : new NativeMethods.IShellItem(intPtr4));
				}
			}

			// Token: 0x060006ED RID: 1773 RVA: 0x00022454 File Offset: 0x00020654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035838, XrefRangeEnd = 1035844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetCurrentSelection(out NativeMethods.IShellItem ppsi)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetCurrentSelection_Public_Abstract_Virtual_New_Void_byref_IShellItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					ppsi = ((intPtr4 == 0) ? null : new NativeMethods.IShellItem(intPtr4));
				}
			}

			// Token: 0x060006EE RID: 1774 RVA: 0x000224D0 File Offset: 0x000206D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035844, XrefRangeEnd = 1035845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetFileName([In] string pszName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(pszName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileName_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006EF RID: 1775 RVA: 0x00022534 File Offset: 0x00020734
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035845, XrefRangeEnd = 1035849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetFileName(out string pszName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetFileName_Public_Abstract_Virtual_New_Void_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					pszName = IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060006F0 RID: 1776 RVA: 0x000225A8 File Offset: 0x000207A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035849, XrefRangeEnd = 1035850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetTitle([In] string pszTitle)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(pszTitle);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetTitle_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006F1 RID: 1777 RVA: 0x0002260C File Offset: 0x0002080C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035850, XrefRangeEnd = 1035851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetOkButtonLabel([In] string pszText)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(pszText);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetOkButtonLabel_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006F2 RID: 1778 RVA: 0x00022670 File Offset: 0x00020870
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035851, XrefRangeEnd = 1035852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetFileNameLabel([In] string pszLabel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(pszLabel);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileNameLabel_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006F3 RID: 1779 RVA: 0x000226D4 File Offset: 0x000208D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035852, XrefRangeEnd = 1035858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetResult(out NativeMethods.IShellItem ppsi)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_Void_byref_IShellItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					ppsi = ((intPtr4 == 0) ? null : new NativeMethods.IShellItem(intPtr4));
				}
			}

			// Token: 0x060006F4 RID: 1780 RVA: 0x00022750 File Offset: 0x00020950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035858, XrefRangeEnd = 1035862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void AddPlace(NativeMethods.IShellItem psi, int alignment)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(psi);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignment;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_AddPlace_Public_Abstract_Virtual_New_Void_IShellItem_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F5 RID: 1781 RVA: 0x000227C8 File Offset: 0x000209C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035862, XrefRangeEnd = 1035863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetDefaultExtension([In] string pszDefaultExtension)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(pszDefaultExtension);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetDefaultExtension_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006F6 RID: 1782 RVA: 0x0002282C File Offset: 0x00020A2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035863, XrefRangeEnd = 1035864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Close(int hr)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hr;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Close_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006F7 RID: 1783 RVA: 0x0002288C File Offset: 0x00020A8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035864, XrefRangeEnd = 1035865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetClientGuid()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetClientGuid_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x000228DC File Offset: 0x00020ADC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035865, XrefRangeEnd = 1035866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void ClearClientData()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_ClearClientData_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F9 RID: 1785 RVA: 0x0002292C File Offset: 0x00020B2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035866, XrefRangeEnd = 1035867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SetFilter(IntPtr pFilter)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pFilter;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFilter_Public_Abstract_Virtual_New_Void_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006FA RID: 1786 RVA: 0x0002298C File Offset: 0x00020B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035867, XrefRangeEnd = 1035868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetResults(out IntPtr ppenum)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &ppenum;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetResults_Public_Abstract_Virtual_New_Void_byref_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006FB RID: 1787 RVA: 0x000229EC File Offset: 0x00020BEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035868, XrefRangeEnd = 1035869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void GetSelectedItems(out IntPtr ppsai)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &ppsai;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetSelectedItems_Public_Abstract_Virtual_New_Void_byref_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006FC RID: 1788 RVA: 0x00022A4C File Offset: 0x00020C4C
			// Note: this type is marked as 'beforefieldinit'.
			static IFileOpenDialog()
			{
				Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "IFileOpenDialog");
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_UInt32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664045);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileTypes_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664046);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileTypeIndex_Public_Abstract_Virtual_New_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664047);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetFileTypeIndex_Public_Abstract_Virtual_New_Void_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664048);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Advise_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664049);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Unadvise_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664050);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetOptions_Public_Abstract_Virtual_New_Void_EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664051);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetOptions_Public_Abstract_Virtual_New_Void_byref_EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664052);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetDefaultFolder_Public_Abstract_Virtual_New_Void_IShellItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664053);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFolder_Public_Abstract_Virtual_New_Void_IShellItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664054);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetFolder_Public_Abstract_Virtual_New_Void_byref_IShellItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664055);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetCurrentSelection_Public_Abstract_Virtual_New_Void_byref_IShellItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664056);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileName_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664057);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetFileName_Public_Abstract_Virtual_New_Void_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664058);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetTitle_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664059);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetOkButtonLabel_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664060);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFileNameLabel_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664061);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_Void_byref_IShellItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664062);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_AddPlace_Public_Abstract_Virtual_New_Void_IShellItem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664063);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetDefaultExtension_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664064);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_Close_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664065);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetClientGuid_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664066);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_ClearClientData_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664067);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_SetFilter_Public_Abstract_Virtual_New_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664068);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetResults_Public_Abstract_Virtual_New_Void_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664069);
				NativeMethods.IFileOpenDialog.NativeMethodInfoPtr_GetSelectedItems_Public_Abstract_Virtual_New_Void_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods.IFileOpenDialog>.NativeClassPtr, 100664070);
			}

			// Token: 0x060006FD RID: 1789 RVA: 0x00021F2D File Offset: 0x0002012D
			public IFileOpenDialog(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004CB RID: 1227
			private static readonly IntPtr NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_UInt32_IntPtr_0;

			// Token: 0x040004CC RID: 1228
			private static readonly IntPtr NativeMethodInfoPtr_SetFileTypes_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004CD RID: 1229
			private static readonly IntPtr NativeMethodInfoPtr_SetFileTypeIndex_Public_Abstract_Virtual_New_Void_UInt32_0;

			// Token: 0x040004CE RID: 1230
			private static readonly IntPtr NativeMethodInfoPtr_GetFileTypeIndex_Public_Abstract_Virtual_New_Void_byref_UInt32_0;

			// Token: 0x040004CF RID: 1231
			private static readonly IntPtr NativeMethodInfoPtr_Advise_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004D0 RID: 1232
			private static readonly IntPtr NativeMethodInfoPtr_Unadvise_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004D1 RID: 1233
			private static readonly IntPtr NativeMethodInfoPtr_SetOptions_Public_Abstract_Virtual_New_Void_EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique_0;

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeMethodInfoPtr_GetOptions_Public_Abstract_Virtual_New_Void_byref_EnumPrivateSealedvaFO21FOFOFOFOFOFOFOUnique_0;

			// Token: 0x040004D3 RID: 1235
			private static readonly IntPtr NativeMethodInfoPtr_SetDefaultFolder_Public_Abstract_Virtual_New_Void_IShellItem_0;

			// Token: 0x040004D4 RID: 1236
			private static readonly IntPtr NativeMethodInfoPtr_SetFolder_Public_Abstract_Virtual_New_Void_IShellItem_0;

			// Token: 0x040004D5 RID: 1237
			private static readonly IntPtr NativeMethodInfoPtr_GetFolder_Public_Abstract_Virtual_New_Void_byref_IShellItem_0;

			// Token: 0x040004D6 RID: 1238
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentSelection_Public_Abstract_Virtual_New_Void_byref_IShellItem_0;

			// Token: 0x040004D7 RID: 1239
			private static readonly IntPtr NativeMethodInfoPtr_SetFileName_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x040004D8 RID: 1240
			private static readonly IntPtr NativeMethodInfoPtr_GetFileName_Public_Abstract_Virtual_New_Void_byref_String_0;

			// Token: 0x040004D9 RID: 1241
			private static readonly IntPtr NativeMethodInfoPtr_SetTitle_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x040004DA RID: 1242
			private static readonly IntPtr NativeMethodInfoPtr_SetOkButtonLabel_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x040004DB RID: 1243
			private static readonly IntPtr NativeMethodInfoPtr_SetFileNameLabel_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x040004DC RID: 1244
			private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_Void_byref_IShellItem_0;

			// Token: 0x040004DD RID: 1245
			private static readonly IntPtr NativeMethodInfoPtr_AddPlace_Public_Abstract_Virtual_New_Void_IShellItem_Int32_0;

			// Token: 0x040004DE RID: 1246
			private static readonly IntPtr NativeMethodInfoPtr_SetDefaultExtension_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x040004DF RID: 1247
			private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Abstract_Virtual_New_Void_Int32_0;

			// Token: 0x040004E0 RID: 1248
			private static readonly IntPtr NativeMethodInfoPtr_SetClientGuid_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004E1 RID: 1249
			private static readonly IntPtr NativeMethodInfoPtr_ClearClientData_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x040004E2 RID: 1250
			private static readonly IntPtr NativeMethodInfoPtr_SetFilter_Public_Abstract_Virtual_New_Void_IntPtr_0;

			// Token: 0x040004E3 RID: 1251
			private static readonly IntPtr NativeMethodInfoPtr_GetResults_Public_Abstract_Virtual_New_Void_byref_IntPtr_0;

			// Token: 0x040004E4 RID: 1252
			private static readonly IntPtr NativeMethodInfoPtr_GetSelectedItems_Public_Abstract_Virtual_New_Void_byref_IntPtr_0;
		}
	}
}
