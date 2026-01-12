using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000153 RID: 339
	public class Label : TextElement
	{
		// Token: 0x0600117F RID: 4479 RVA: 0x00056608 File Offset: 0x00054808
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 641037, RefRangeEnd = 641043, XrefRangeStart = 641034, XrefRangeEnd = 641037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Label()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Label>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Label.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00056654 File Offset: 0x00054854
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 641052, RefRangeEnd = 641064, XrefRangeStart = 641043, XrefRangeEnd = 641052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Label(string text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Label>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Label.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x000566B8 File Offset: 0x000548B8
		// Note: this type is marked as 'beforefieldinit'.
		static Label()
		{
			Il2CppClassPointerStore<Label>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Label");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Label>.NativeClassPtr);
			Label.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Label>.NativeClassPtr, "ussClassName");
			Label.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Label>.NativeClassPtr, 100665389);
			Label.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Label>.NativeClassPtr, 100665390);
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x00050068 File Offset: 0x0004E268
		public Label(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x00056724 File Offset: 0x00054924
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x00056744 File Offset: 0x00054944
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Label.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Label.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x02000154 RID: 340
		public new class UxmlFactory : UxmlFactory<Label, Label.UxmlTraits>
		{
			// Token: 0x06001185 RID: 4485 RVA: 0x0005675C File Offset: 0x0005495C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641032, RefRangeEnd = 641033, XrefRangeStart = 641029, XrefRangeEnd = 641032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Label.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Label.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001186 RID: 4486 RVA: 0x000567A7 File Offset: 0x000549A7
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<Label.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Label>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Label.UxmlFactory>.NativeClassPtr);
				Label.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Label.UxmlFactory>.NativeClassPtr, 100665392);
			}

			// Token: 0x06001187 RID: 4487 RVA: 0x000567DB File Offset: 0x000549DB
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C63 RID: 3171
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000155 RID: 341
		public new class UxmlTraits : TextElement.UxmlTraits
		{
			// Token: 0x06001188 RID: 4488 RVA: 0x000567E4 File Offset: 0x000549E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641033, XrefRangeEnd = 641034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Label.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Label.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001189 RID: 4489 RVA: 0x0005682F File Offset: 0x00054A2F
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<Label.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Label>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Label.UxmlTraits>.NativeClassPtr);
				Label.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Label.UxmlTraits>.NativeClassPtr, 100665393);
			}

			// Token: 0x0600118A RID: 4490 RVA: 0x00050247 File Offset: 0x0004E447
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C64 RID: 3172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
