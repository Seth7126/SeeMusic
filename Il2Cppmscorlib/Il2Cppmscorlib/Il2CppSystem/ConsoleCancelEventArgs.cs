using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000178 RID: 376
	[Serializable]
	public sealed class ConsoleCancelEventArgs : EventArgs
	{
		// Token: 0x06001409 RID: 5129 RVA: 0x0007AEB0 File Offset: 0x000790B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1255858, RefRangeEnd = 1255859, XrefRangeStart = 1255854, XrefRangeEnd = 1255858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleCancelEventArgs(ConsoleSpecialKey type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleCancelEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_ConsoleSpecialKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0007AF10 File Offset: 0x00079110
		public unsafe bool Cancel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleCancelEventArgs.NativeMethodInfoPtr_get_Cancel_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0007AF60 File Offset: 0x00079160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1255859, XrefRangeEnd = 1255862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleCancelEventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleCancelEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0007AFAC File Offset: 0x000791AC
		// Note: this type is marked as 'beforefieldinit'.
		static ConsoleCancelEventArgs()
		{
			Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ConsoleCancelEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr);
			ConsoleCancelEventArgs.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr, "_type");
			ConsoleCancelEventArgs.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr, "<Cancel>k__BackingField");
			ConsoleCancelEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_ConsoleSpecialKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr, 100666462);
			ConsoleCancelEventArgs.NativeMethodInfoPtr_get_Cancel_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr, 100666463);
			ConsoleCancelEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleCancelEventArgs>.NativeClassPtr, 100666464);
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x000328E4 File Offset: 0x00030AE4
		public ConsoleCancelEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0007B040 File Offset: 0x00079240
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x0007B068 File Offset: 0x00079268
		public unsafe ConsoleSpecialKey _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConsoleCancelEventArgs.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConsoleCancelEventArgs.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0007B08C File Offset: 0x0007928C
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x0007B0B4 File Offset: 0x000792B4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConsoleCancelEventArgs.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConsoleCancelEventArgs.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x040011FA RID: 4602
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x040011FB RID: 4603
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040011FC RID: 4604
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ConsoleSpecialKey_0;

		// Token: 0x040011FD RID: 4605
		private static readonly IntPtr NativeMethodInfoPtr_get_Cancel_Public_get_Boolean_0;

		// Token: 0x040011FE RID: 4606
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
