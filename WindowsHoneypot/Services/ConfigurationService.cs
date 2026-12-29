using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WindowsHoneypot.Models;

namespace WindowsHoneypot.Services
{
    public sealed class ConfigurationService
    {
        private readonly string _path;

        public ConfigurationService(string path)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
        }

        public HoneypotConfiguration Load()
        {
            if (!File.Exists(_path))
            {
                return HoneypotConfiguration.CreateDefault();
            }

            var configuration = JsonFileStore.Read<HoneypotConfiguration>(_path);
            if (configuration == null)
            {
                throw new InvalidDataException("配置文件为空或格式无效。");
            }

            Validate(configuration);
            return configuration;
        }

        public void Save(HoneypotConfiguration configuration)
        {
            Validate(configuration);
            JsonFileStore.Write(_path, configuration.Copy());
        }

        public static void Validate(HoneypotConfiguration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            if (configuration.Ports == null || configuration.ProtectedAddresses == null)
            {
                throw new InvalidDataException("端口或保护地址配置缺失。");
            }

            if (configuration.Ports.Count > 100)
            {
                throw new InvalidDataException("最多允许配置 100 个监听端口。");
            }

            var duplicatePort = configuration.Ports.GroupBy(port => port.Port).FirstOrDefault(group => group.Count() > 1);
            if (duplicatePort != null)
            {
                throw new InvalidDataException("端口 " + duplicatePort.Key + " 被重复配置。");
            }

            var duplicateId = configuration.Ports.GroupBy(port => port.Id, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(group => group.Count() > 1);
            if (duplicateId != null)
            {
                throw new InvalidDataException("端口标识 \"" + duplicateId.Key + "\" 被重复配置。");
            }

            foreach (var port in configuration.Ports)
            {
                if (string.IsNullOrWhiteSpace(port.Id) || port.Id.Length > 64)
                {
                    throw new InvalidDataException("端口标识不能为空，且不能超过 64 个字符。");
                }

                if (string.IsNullOrWhiteSpace(port.Name) || port.Name.Trim().Length > 50)
                {
                    throw new InvalidDataException("服务名称不能为空，且不能超过 50 个字符。");
                }

                if (port.Port < 1 || port.Port > 65535)
                {
                    throw new InvalidDataException("端口 " + port.Port + " 无效，有效范围为 1-65535。");
                }

                if ((port.Description ?? string.Empty).Length > 200)
                {
                    throw new InvalidDataException("端口 " + port.Port + " 的说明不能超过 200 个字符。");
                }
            }

            if (configuration.ProtectedAddresses.Count > 128)
            {
                throw new InvalidDataException("保护地址最多允许 128 项。");
            }

            foreach (var network in configuration.ProtectedAddresses)
            {
                if (!IPNetwork.IsValid(network))
                {
                    throw new InvalidDataException("保护地址 \"" + network + "\" 无效，请使用 IP 或 CIDR 格式。");
                }
            }
        }
    }
}
