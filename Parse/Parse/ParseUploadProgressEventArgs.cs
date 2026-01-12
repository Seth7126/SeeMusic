using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse
{
	// Token: 0x0200009F RID: 159
	public class ParseUploadProgressEventArgs : EventArgs
	{
		// Token: 0x06000584 RID: 1412 RVA: 0x0001F228 File Offset: 0x0001D428
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1017135, RefRangeEnd = 1017137, XrefRangeStart = 1017131, XrefRangeEnd = 1017135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseUploadProgressEventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUploadProgressEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001F274 File Offset: 0x0001D474
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001F2C4 File Offset: 0x0001D4C4
		public unsafe double Progress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUploadProgressEventArgs.NativeMethodInfoPtr_get_Progress_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUploadProgressEventArgs.NativeMethodInfoPtr_set_Progress_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001F318 File Offset: 0x0001D518
		// Note: this type is marked as 'beforefieldinit'.
		static ParseUploadProgressEventArgs()
		{
			Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseUploadProgressEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr);
			ParseUploadProgressEventArgs.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr, "<Progress>k__BackingField");
			ParseUploadProgressEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr, 100663989);
			ParseUploadProgressEventArgs.NativeMethodInfoPtr_get_Progress_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr, 100663990);
			ParseUploadProgressEventArgs.NativeMethodInfoPtr_set_Progress_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUploadProgressEventArgs>.NativeClassPtr, 100663991);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00009018 File Offset: 0x00007218
		public ParseUploadProgressEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001F398 File Offset: 0x0001D598
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0001F3C0 File Offset: 0x0001D5C0
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUploadProgressEventArgs.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUploadProgressEventArgs.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_get_Progress_Public_get_Double_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_set_Progress_Public_set_Void_Double_0;
	}
}
