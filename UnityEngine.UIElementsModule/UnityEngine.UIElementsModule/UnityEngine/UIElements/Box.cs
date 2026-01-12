using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200012D RID: 301
	public class Box : VisualElement
	{
		// Token: 0x06000FDB RID: 4059 RVA: 0x0004FB48 File Offset: 0x0004DD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639222, XrefRangeEnd = 639231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Box()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Box>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Box.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0004FB94 File Offset: 0x0004DD94
		// Note: this type is marked as 'beforefieldinit'.
		static Box()
		{
			Il2CppClassPointerStore<Box>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Box");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Box>.NativeClassPtr);
			Box.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Box>.NativeClassPtr, "ussClassName");
			Box.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Box>.NativeClassPtr, 100665250);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00003CDC File Offset: 0x00001EDC
		public Box(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0004FBEC File Offset: 0x0004DDEC
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x0004FC0C File Offset: 0x0004DE0C
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Box.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Box.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200012E RID: 302
		public new class UxmlFactory : UxmlFactory<Box>
		{
			// Token: 0x06000FE0 RID: 4064 RVA: 0x0004FC24 File Offset: 0x0004DE24
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 639221, RefRangeEnd = 639222, XrefRangeStart = 639218, XrefRangeEnd = 639221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Box.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Box.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FE1 RID: 4065 RVA: 0x0004FC6F File Offset: 0x0004DE6F
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<Box.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Box>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Box.UxmlFactory>.NativeClassPtr);
				Box.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Box.UxmlFactory>.NativeClassPtr, 100665252);
			}

			// Token: 0x06000FE2 RID: 4066 RVA: 0x0004FCA3 File Offset: 0x0004DEA3
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B76 RID: 2934
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
