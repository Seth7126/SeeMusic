using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200019E RID: 414
	public class WebRequestPrefixElement : Object
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0007B28C File Offset: 0x0007948C
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x0007B2E4 File Offset: 0x000794E4
		public unsafe IWebRequestCreate Creator
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 592015, RefRangeEnd = 592016, XrefRangeStart = 591992, XrefRangeEnd = 592015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestPrefixElement.NativeMethodInfoPtr_get_Creator_Public_get_IWebRequestCreate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebRequestCreate>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestPrefixElement.NativeMethodInfoPtr_set_Creator_Public_set_Void_IWebRequestCreate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0007B340 File Offset: 0x00079540
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequestPrefixElement(string P, IWebRequestCreate C)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(P);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(C);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestPrefixElement.NativeMethodInfoPtr__ctor_Public_Void_String_IWebRequestCreate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0007B3BC File Offset: 0x000795BC
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequestPrefixElement()
		{
			Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebRequestPrefixElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr);
			WebRequestPrefixElement.NativeFieldInfoPtr_Prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr, "Prefix");
			WebRequestPrefixElement.NativeFieldInfoPtr_creator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr, "creator");
			WebRequestPrefixElement.NativeFieldInfoPtr_creatorType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr, "creatorType");
			WebRequestPrefixElement.NativeMethodInfoPtr_get_Creator_Public_get_IWebRequestCreate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr, 100666382);
			WebRequestPrefixElement.NativeMethodInfoPtr_set_Creator_Public_set_Void_IWebRequestCreate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr, 100666383);
			WebRequestPrefixElement.NativeMethodInfoPtr__ctor_Public_Void_String_IWebRequestCreate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestPrefixElement>.NativeClassPtr, 100666384);
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0000257C File Offset: 0x0000077C
		public WebRequestPrefixElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x0007B464 File Offset: 0x00079664
		// (set) Token: 0x060017EA RID: 6122 RVA: 0x0007B48D File Offset: 0x0007968D
		public unsafe string Prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestPrefixElement.NativeFieldInfoPtr_Prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestPrefixElement.NativeFieldInfoPtr_Prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x0007B4B4 File Offset: 0x000796B4
		// (set) Token: 0x060017EC RID: 6124 RVA: 0x0007B4E8 File Offset: 0x000796E8
		public unsafe IWebRequestCreate creator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestPrefixElement.NativeFieldInfoPtr_creator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebRequestCreate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestPrefixElement.NativeFieldInfoPtr_creator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x0007B510 File Offset: 0x00079710
		// (set) Token: 0x060017EE RID: 6126 RVA: 0x0007B544 File Offset: 0x00079744
		public unsafe Type creatorType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestPrefixElement.NativeFieldInfoPtr_creatorType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebRequestPrefixElement.NativeFieldInfoPtr_creatorType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013D2 RID: 5074
		private static readonly IntPtr NativeFieldInfoPtr_Prefix;

		// Token: 0x040013D3 RID: 5075
		private static readonly IntPtr NativeFieldInfoPtr_creator;

		// Token: 0x040013D4 RID: 5076
		private static readonly IntPtr NativeFieldInfoPtr_creatorType;

		// Token: 0x040013D5 RID: 5077
		private static readonly IntPtr NativeMethodInfoPtr_get_Creator_Public_get_IWebRequestCreate_0;

		// Token: 0x040013D6 RID: 5078
		private static readonly IntPtr NativeMethodInfoPtr_set_Creator_Public_set_Void_IWebRequestCreate_0;

		// Token: 0x040013D7 RID: 5079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_IWebRequestCreate_0;
	}
}
