using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200004A RID: 74
	public class IMediaApiItem : Il2CppObjectBase
	{
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001CFBC File Offset: 0x0001B1BC
		public unsafe virtual int Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaApiItem.NativeMethodInfoPtr_get_Index_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001D018 File Offset: 0x0001B218
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaApiItem.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001D070 File Offset: 0x0001B270
		public unsafe virtual MediaApi MediaApi
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaApiItem.NativeMethodInfoPtr_get_MediaApi_Public_Abstract_Virtual_New_get_MediaApi_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001D0CC File Offset: 0x0001B2CC
		// Note: this type is marked as 'beforefieldinit'.
		static IMediaApiItem()
		{
			Il2CppClassPointerStore<IMediaApiItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "IMediaApiItem");
			IMediaApiItem.NativeMethodInfoPtr_get_Index_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaApiItem>.NativeClassPtr, 100663961);
			IMediaApiItem.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaApiItem>.NativeClassPtr, 100663962);
			IMediaApiItem.NativeMethodInfoPtr_get_MediaApi_Public_Abstract_Virtual_New_get_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaApiItem>.NativeClassPtr, 100663963);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001D12E File Offset: 0x0001B32E
		public IMediaApiItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaApi_Public_Abstract_Virtual_New_get_MediaApi_0;
	}
}
