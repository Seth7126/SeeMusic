using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse
{
	// Token: 0x02000020 RID: 32
	public class ParseDownloadProgressEventArgs : EventArgs
	{
		// Token: 0x06000149 RID: 329 RVA: 0x00008EA8 File Offset: 0x000070A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1009260, RefRangeEnd = 1009262, XrefRangeStart = 1009256, XrefRangeEnd = 1009260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseDownloadProgressEventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDownloadProgressEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00008EF4 File Offset: 0x000070F4
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00008F44 File Offset: 0x00007144
		public unsafe double Progress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDownloadProgressEventArgs.NativeMethodInfoPtr_get_Progress_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDownloadProgressEventArgs.NativeMethodInfoPtr_set_Progress_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008F98 File Offset: 0x00007198
		// Note: this type is marked as 'beforefieldinit'.
		static ParseDownloadProgressEventArgs()
		{
			Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseDownloadProgressEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr);
			ParseDownloadProgressEventArgs.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr, "<Progress>k__BackingField");
			ParseDownloadProgressEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr, 100663462);
			ParseDownloadProgressEventArgs.NativeMethodInfoPtr_get_Progress_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr, 100663463);
			ParseDownloadProgressEventArgs.NativeMethodInfoPtr_set_Progress_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDownloadProgressEventArgs>.NativeClassPtr, 100663464);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009018 File Offset: 0x00007218
		public ParseDownloadProgressEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00009024 File Offset: 0x00007224
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000904C File Offset: 0x0000724C
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseDownloadProgressEventArgs.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseDownloadProgressEventArgs.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_get_Progress_Public_get_Double_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_set_Progress_Public_set_Void_Double_0;
	}
}
