using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000165 RID: 357
	public class ProgressBar : AbstractProgressBar
	{
		// Token: 0x060012AB RID: 4779 RVA: 0x0005AFC8 File Offset: 0x000591C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642106, XrefRangeEnd = 642110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProgressBar()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProgressBar>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProgressBar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0005B013 File Offset: 0x00059213
		// Note: this type is marked as 'beforefieldinit'.
		static ProgressBar()
		{
			Il2CppClassPointerStore<ProgressBar>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ProgressBar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProgressBar>.NativeClassPtr);
			ProgressBar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProgressBar>.NativeClassPtr, 100665485);
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0005B04C File Offset: 0x0005924C
		public ProgressBar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000166 RID: 358
		public new class UxmlFactory : UxmlFactory<ProgressBar, AbstractProgressBar.UxmlTraits>
		{
			// Token: 0x060012AE RID: 4782 RVA: 0x0005B058 File Offset: 0x00059258
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 642105, RefRangeEnd = 642106, XrefRangeStart = 642102, XrefRangeEnd = 642105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProgressBar.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProgressBar.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012AF RID: 4783 RVA: 0x0005B0A3 File Offset: 0x000592A3
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<ProgressBar.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProgressBar>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProgressBar.UxmlFactory>.NativeClassPtr);
				ProgressBar.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProgressBar.UxmlFactory>.NativeClassPtr, 100665486);
			}

			// Token: 0x060012B0 RID: 4784 RVA: 0x0005B0D7 File Offset: 0x000592D7
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D1A RID: 3354
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
