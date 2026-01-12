using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000E4 RID: 228
	public class XmlUrlResolver : XmlResolver
	{
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x00072B38 File Offset: 0x00070D38
		public unsafe static XmlDownloadManager DownloadManager
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 513647, RefRangeEnd = 513649, XrefRangeStart = 513637, XrefRangeEnd = 513647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlUrlResolver.NativeMethodInfoPtr_get_DownloadManager_Private_Static_get_XmlDownloadManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDownloadManager>(intPtr3) : null;
			}
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00072B80 File Offset: 0x00070D80
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlUrlResolver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlUrlResolver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00072BCC File Offset: 0x00070DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 513649, XrefRangeEnd = 513677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(absoluteUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(role);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ofObjectToReturn);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlUrlResolver.NativeMethodInfoPtr_GetEntity_Public_Virtual_Object_Uri_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00072C74 File Offset: 0x00070E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 513677, XrefRangeEnd = 513678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(relativeUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlUrlResolver.NativeMethodInfoPtr_ResolveUri_Public_Virtual_Uri_Uri_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00072D04 File Offset: 0x00070F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 513678, XrefRangeEnd = 513694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<Object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(absoluteUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(role);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ofObjectToReturn);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlUrlResolver.NativeMethodInfoPtr_GetEntityAsync_Public_Virtual_Task_1_Object_Uri_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Object>>(intPtr3) : null;
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00072DAC File Offset: 0x00070FAC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlUrlResolver()
		{
			Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlUrlResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr);
			XmlUrlResolver.NativeFieldInfoPtr_s_DownloadManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, "s_DownloadManager");
			XmlUrlResolver.NativeFieldInfoPtr__credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, "_credentials");
			XmlUrlResolver.NativeFieldInfoPtr__proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, "_proxy");
			XmlUrlResolver.NativeFieldInfoPtr__cachePolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, "_cachePolicy");
			XmlUrlResolver.NativeMethodInfoPtr_get_DownloadManager_Private_Static_get_XmlDownloadManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, 100666261);
			XmlUrlResolver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, 100666262);
			XmlUrlResolver.NativeMethodInfoPtr_GetEntity_Public_Virtual_Object_Uri_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, 100666263);
			XmlUrlResolver.NativeMethodInfoPtr_ResolveUri_Public_Virtual_Uri_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, 100666264);
			XmlUrlResolver.NativeMethodInfoPtr_GetEntityAsync_Public_Virtual_Task_1_Object_Uri_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, 100666265);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00072E90 File Offset: 0x00071090
		public XmlUrlResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x00072E9C File Offset: 0x0007109C
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x00072EC7 File Offset: 0x000710C7
		public unsafe static Object s_DownloadManager
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlUrlResolver.NativeFieldInfoPtr_s_DownloadManager, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlUrlResolver.NativeFieldInfoPtr_s_DownloadManager, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x00072EDC File Offset: 0x000710DC
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x00072F10 File Offset: 0x00071110
		public unsafe ICredentials _credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver.NativeFieldInfoPtr__credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver.NativeFieldInfoPtr__credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x00072F38 File Offset: 0x00071138
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x00072F6C File Offset: 0x0007116C
		public unsafe IWebProxy _proxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver.NativeFieldInfoPtr__proxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver.NativeFieldInfoPtr__proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x00072F94 File Offset: 0x00071194
		// (set) Token: 0x06001435 RID: 5173 RVA: 0x00072FC8 File Offset: 0x000711C8
		public unsafe RequestCachePolicy _cachePolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver.NativeFieldInfoPtr__cachePolicy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver.NativeFieldInfoPtr__cachePolicy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001134 RID: 4404
		private static readonly IntPtr NativeFieldInfoPtr_s_DownloadManager;

		// Token: 0x04001135 RID: 4405
		private static readonly IntPtr NativeFieldInfoPtr__credentials;

		// Token: 0x04001136 RID: 4406
		private static readonly IntPtr NativeFieldInfoPtr__proxy;

		// Token: 0x04001137 RID: 4407
		private static readonly IntPtr NativeFieldInfoPtr__cachePolicy;

		// Token: 0x04001138 RID: 4408
		private static readonly IntPtr NativeMethodInfoPtr_get_DownloadManager_Private_Static_get_XmlDownloadManager_0;

		// Token: 0x04001139 RID: 4409
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400113A RID: 4410
		private static readonly IntPtr NativeMethodInfoPtr_GetEntity_Public_Virtual_Object_Uri_String_Type_0;

		// Token: 0x0400113B RID: 4411
		private static readonly IntPtr NativeMethodInfoPtr_ResolveUri_Public_Virtual_Uri_Uri_String_0;

		// Token: 0x0400113C RID: 4412
		private static readonly IntPtr NativeMethodInfoPtr_GetEntityAsync_Public_Virtual_Task_1_Object_Uri_String_Type_0;

		// Token: 0x020000E5 RID: 229
		[ObfuscatedName("System.Xml.XmlUrlResolver/<GetEntityAsync>d__15")]
		public sealed class _GetEntityAsync_d__15 : ValueType
		{
			// Token: 0x06001436 RID: 5174 RVA: 0x00072FF0 File Offset: 0x000711F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 513595, XrefRangeEnd = 513631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlUrlResolver._GetEntityAsync_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001437 RID: 5175 RVA: 0x00073038 File Offset: 0x00071238
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 513631, XrefRangeEnd = 513637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlUrlResolver._GetEntityAsync_d__15.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001438 RID: 5176 RVA: 0x00073098 File Offset: 0x00071298
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEntityAsync_d__15()
			{
				Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlUrlResolver>.NativeClassPtr, "<GetEntityAsync>d__15");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr);
				XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, "<>1__state");
				XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, "<>t__builder");
				XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_ofObjectToReturn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, "ofObjectToReturn");
				XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_absoluteUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, "absoluteUri");
				XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_field_Public_XmlUrlResolver_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, "<>4__this");
				XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, "<>u__1");
				XmlUrlResolver._GetEntityAsync_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, 100666266);
				XmlUrlResolver._GetEntityAsync_d__15.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr, 100666267);
			}

			// Token: 0x06001439 RID: 5177 RVA: 0x0000A113 File Offset: 0x00008313
			public _GetEntityAsync_d__15(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600143A RID: 5178 RVA: 0x00073163 File Offset: 0x00071363
			public _GetEntityAsync_d__15()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlUrlResolver._GetEntityAsync_d__15>.NativeClassPtr))
			{
			}

			// Token: 0x17000671 RID: 1649
			// (get) Token: 0x0600143B RID: 5179 RVA: 0x00073178 File Offset: 0x00071378
			// (set) Token: 0x0600143C RID: 5180 RVA: 0x000731A0 File Offset: 0x000713A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000672 RID: 1650
			// (get) Token: 0x0600143D RID: 5181 RVA: 0x000731C4 File Offset: 0x000713C4
			// (set) Token: 0x0600143E RID: 5182 RVA: 0x000731F8 File Offset: 0x000713F8
			public unsafe AsyncTaskMethodBuilder<Object> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000673 RID: 1651
			// (get) Token: 0x0600143F RID: 5183 RVA: 0x00073220 File Offset: 0x00071420
			// (set) Token: 0x06001440 RID: 5184 RVA: 0x00073254 File Offset: 0x00071454
			public unsafe Type ofObjectToReturn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_ofObjectToReturn);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_ofObjectToReturn), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000674 RID: 1652
			// (get) Token: 0x06001441 RID: 5185 RVA: 0x0007327C File Offset: 0x0007147C
			// (set) Token: 0x06001442 RID: 5186 RVA: 0x000732B0 File Offset: 0x000714B0
			public unsafe Uri absoluteUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_absoluteUri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_absoluteUri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000675 RID: 1653
			// (get) Token: 0x06001443 RID: 5187 RVA: 0x000732D8 File Offset: 0x000714D8
			// (set) Token: 0x06001444 RID: 5188 RVA: 0x0007330C File Offset: 0x0007150C
			public unsafe XmlUrlResolver field_Public_XmlUrlResolver_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_field_Public_XmlUrlResolver_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlUrlResolver>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr_field_Public_XmlUrlResolver_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000676 RID: 1654
			// (get) Token: 0x06001445 RID: 5189 RVA: 0x00073334 File Offset: 0x00071534
			// (set) Token: 0x06001446 RID: 5190 RVA: 0x00073368 File Offset: 0x00071568
			public unsafe ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUrlResolver._GetEntityAsync_d__15.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400113D RID: 4413
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400113E RID: 4414
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400113F RID: 4415
			private static readonly IntPtr NativeFieldInfoPtr_ofObjectToReturn;

			// Token: 0x04001140 RID: 4416
			private static readonly IntPtr NativeFieldInfoPtr_absoluteUri;

			// Token: 0x04001141 RID: 4417
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_XmlUrlResolver_0;

			// Token: 0x04001142 RID: 4418
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001143 RID: 4419
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001144 RID: 4420
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
